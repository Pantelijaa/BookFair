using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Core.UseCases
{
    public class ForumService : IForumService
    {
        private readonly IUnitOfWork _uow;
        private readonly IForumRepository _forumRepository;
        private readonly IForumCommentRepository _commentRepository;
        private readonly ICommentReactionRepository _reactionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public ForumService(
            IUnitOfWork uow,
            IForumRepository forumRepository,
            IForumCommentRepository commentRepository,
            ICommentReactionRepository reactionRepository,
            IUserRepository userRepository,
            IServiceRepository serviceRepository,
            IMapper mapper)
        {
            _uow = uow;
            _forumRepository = forumRepository;
            _commentRepository = commentRepository;
            _reactionRepository = reactionRepository;
            _userRepository = userRepository;
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public void CreateForum(CreateForumDto dto, long serviceProviderId)
        {
            ServiceProvider serviceProvider = GetServiceProvider(serviceProviderId);
            Forum forum = new Forum(serviceProvider, dto.Title.Trim(), dto.Description.Trim());
            _forumRepository.Insert(forum);
        }

        public List<ForumListItemDto> GetVisibleForums(long serviceProviderId)
        {
            return _mapper.Map<List<ForumListItemDto>>(_forumRepository.GetVisibleForums(serviceProviderId));
        }

        public List<ForumListItemDto> Search(string? titlePart, string? descriptionPart, long serviceProviderId)
        {
            return _mapper.Map<List<ForumListItemDto>>(_forumRepository.Search(titlePart, descriptionPart, serviceProviderId));
        }

        public ForumDetailsDto? GetDetails(long forumId, long serviceProviderId)
        {
            Forum? forum = _forumRepository.GetById(forumId, serviceProviderId);
            if (forum == null)
            {
                return null;
            }

            List<ForumComment> comments = _commentRepository.GetByForumId(forum);
            foreach (ForumComment comment in comments)
            {
                List<CommentReaction> reactions = _reactionRepository.GetByCommentId(comment);
                foreach (CommentReaction reaction in reactions)
                {
                    comment.AddReaction(reaction);
                }
                forum.AddComment(comment);
            }

            return MapToDetailsDto(forum, serviceProviderId);
        }

        public void AddComment(long forumId, long serviceProviderId, string content)
        {
            Forum forum = _forumRepository.GetById(forumId, serviceProviderId) ?? throw new InvalidOperationException("Forum nije pronađen.");
            if (forum.Status == ForumStatus.Closed)
            {
                throw new InvalidOperationException("Na zatvorenom forumu nije moguće dodati komentar.");
            }

            ServiceProvider serviceProvider = GetServiceProvider(serviceProviderId);
            City? authorCity = GetPrimaryServiceCity(serviceProviderId);
            ForumComment comment = new ForumComment(forum, serviceProvider, authorCity, content.Trim());
            _commentRepository.Insert(comment);
        }

        public void ToggleReaction(long commentId, long serviceProviderId, bool isLike)
        {
            ServiceProvider serviceProvider = GetServiceProvider(serviceProviderId);
            ReactionType newType = isLike ? ReactionType.Like : ReactionType.Dislike;
            CommentReaction? existingReaction = _reactionRepository.GetReaction(commentId, serviceProviderId);

            if (existingReaction == null)
            {
                ForumComment dummyComment = CreateDummyComment(commentId, serviceProvider);
                CommentReaction reaction = new CommentReaction(dummyComment, serviceProvider, newType);
                _reactionRepository.Insert(reaction);
                return;
            }

            if (existingReaction.Type == newType)
            {
                _reactionRepository.Delete(existingReaction.Id);
                return;
            }

            existingReaction.ChangeType(newType);
            _reactionRepository.Update(existingReaction);
        }

        public bool CanCloseForum(long forumId, long serviceProviderId)
        {
            Forum forum = _forumRepository.GetById(forumId, serviceProviderId) ?? throw new InvalidOperationException("Forum nije pronađen.");
            return forum.CanCloseForum(serviceProviderId);
        }

        public void CloseForum(long forumId, long serviceProviderId)
        {
            Forum forum = _forumRepository.GetById(forumId, serviceProviderId) ?? throw new InvalidOperationException("Forum nije pronađen.");
            if (!forum.CanCloseForum(serviceProviderId))
            {
                throw new InvalidOperationException("Samo kreator može da zatvori forum.");
            }

            forum.Close();
            _forumRepository.Update(forum);
        }

        private ForumDetailsDto MapToDetailsDto(Forum forum, long serviceProviderId)
        {
            return new ForumDetailsDto
            {
                Id = forum.Id,
                Title = forum.Title,
                Description = forum.Description,
                CreatorName = $"{forum.Creator.Name} {forum.Creator.Surname}",
                CreationTime = forum.CreationTime,
                Status = forum.Status == ForumStatus.Open ? "Otvoren" : "Zatvoren",
                CanClose = forum.CanCloseForum(serviceProviderId),
                Comments = forum.Comments.Select(comment => new ForumCommentDto
                {
                    Id = comment.Id,
                    AuthorName = $"{comment.Author.Name} {comment.Author.Surname}",
                    AuthorCityName = comment.AuthorCity?.Name,
                    Content = comment.Content,
                    CreationTime = comment.CreationTime,
                    LikeCount = comment.GetLikeCount(),
                    DislikeCount = comment.GetDislikeCount(),
                    CurrentUserLiked = comment.Reactions.Any(r => r.Author.Id == serviceProviderId && r.Type == ReactionType.Like),
                    CurrentUserDisliked = comment.Reactions.Any(r => r.Author.Id == serviceProviderId && r.Type == ReactionType.Dislike)
                }).ToList()
            };
        }

        private ServiceProvider GetServiceProvider(long serviceProviderId)
        {
            User user = _userRepository.GetById(serviceProviderId) ?? throw new InvalidOperationException("Serviser nije pronađen.");
            if (user.Role != Role.Servicer)
            {
                throw new InvalidOperationException("Prijavljeni korisnik nije serviser.");
            }

            return new ServiceProvider(user.Id, user.Username, user.Password, user.Name, user.Surname, user.BirthDay);
        }

        private City? GetPrimaryServiceCity(long serviceProviderId)
        {
            Service? service = _serviceRepository.GetByProviderId(serviceProviderId).FirstOrDefault();
            return service?.City;
        }

        private ForumComment CreateDummyComment(long commentId, ServiceProvider serviceProvider)
        {
            Forum dummyForum = new Forum(0, serviceProvider, string.Empty, string.Empty, DateTime.Now, ForumStatus.Open);
            return new ForumComment(commentId, dummyForum, serviceProvider, null, string.Empty, DateTime.Now);
        }
    }
}
