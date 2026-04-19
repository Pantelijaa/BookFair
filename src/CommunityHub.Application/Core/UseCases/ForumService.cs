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
        private readonly IUnitOfWork _unitOfWork;
        private readonly IForumRepository _forumRepository;
        private readonly IForumCommentRepository _commentRepository;
        private readonly ICommentReactionRepository _reactionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public ForumService(
            IUnitOfWork unitOfWork,
            IForumRepository forumRepository,
            IForumCommentRepository commentRepository,
            ICommentReactionRepository reactionRepository,
            IUserRepository userRepository,
            IServiceRepository serviceRepository,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _forumRepository = forumRepository;
            _commentRepository = commentRepository;
            _reactionRepository = reactionRepository;
            _userRepository = userRepository;
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public void CreateForum(CreateForumDto dto, long serviceProviderId)
        {
            _unitOfWork.ExecuteInTransaction(() =>
            {
                ServiceProvider serviceProvider = GetServiceProvider(serviceProviderId);
                Forum forum = new Forum(serviceProvider, dto.Title.Trim(), dto.Description.Trim());
                _forumRepository.Insert(forum);
            });
        }

        public List<ForumListItemDto> GetVisibleForums(long serviceProviderId)
        {
            return _mapper.Map<List<ForumListItemDto>>(_forumRepository.GetVisibleForums(serviceProviderId));
        }

        public List<ForumListItemDto> Search(string? titleQuery, string? descriptionQuery, long serviceProviderId)
        {
            return _mapper.Map<List<ForumListItemDto>>(_forumRepository.Search(titleQuery, descriptionQuery, serviceProviderId));
        }

        public ForumDetailsDto? GetDetails(long forumId, long serviceProviderId)
        {
            Forum? forum = _forumRepository.GetById(forumId, serviceProviderId);
            if (forum == null)
            {
                return null;
            }

            AddCommentsWithReactions(forum);
            return MapToDetailsDto(forum, serviceProviderId);
        }

        public void AddComment(long forumId, long serviceProviderId, string content)
        {
            _unitOfWork.ExecuteInTransaction(() =>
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
            });
        }

        public void ToggleReaction(long commentId, long serviceProviderId, bool isLike)
        {
            _unitOfWork.ExecuteInTransaction(() =>
            {
                ServiceProvider serviceProvider = GetServiceProvider(serviceProviderId);
                ReactionType reactionType = isLike ? ReactionType.Like : ReactionType.Dislike;
                CommentReaction? existingReaction = _reactionRepository.GetReaction(commentId, serviceProviderId);

                if (existingReaction == null)
                {
                    AddReaction(commentId, serviceProvider, reactionType);
                    return;
                }

                if (existingReaction.Type == reactionType)
                {
                    RemoveReaction(existingReaction);
                    return;
                }

                ChangeReaction(existingReaction, reactionType);
            });
        }

        public bool CanCloseForum(long forumId, long serviceProviderId)
        {
            Forum forum = _forumRepository.GetById(forumId, serviceProviderId) ?? throw new InvalidOperationException("Forum nije pronađen.");
            return forum.CanCloseForum(serviceProviderId);
        }

        public void CloseForum(long forumId, long serviceProviderId)
        {
            _unitOfWork.ExecuteInTransaction(() =>
            {
                Forum forum = _forumRepository.GetById(forumId, serviceProviderId) ?? throw new InvalidOperationException("Forum nije pronađen.");
                if (!forum.CanCloseForum(serviceProviderId))
                {
                    throw new InvalidOperationException("Samo kreator može da zatvori forum.");
                }

                forum.Close();
                _forumRepository.Update(forum);
            });
        }

        private void AddCommentsWithReactions(Forum forum)
        {
            List<ForumComment> comments = _commentRepository.GetByForumId(forum);
            foreach (ForumComment comment in comments)
            {
                AddReactions(comment);
                forum.AddComment(comment);
            }
        }

        private void AddReactions(ForumComment comment)
        {
            foreach (CommentReaction reaction in _reactionRepository.GetByCommentId(comment))
            {
                comment.AddReaction(reaction);
            }
        }

        private void AddReaction(long commentId, ServiceProvider serviceProvider, ReactionType reactionType)
        {
            ForumComment reactionComment = CreateReactionComment(commentId, serviceProvider);
            CommentReaction reaction = new CommentReaction(reactionComment, serviceProvider, reactionType);
            _reactionRepository.Insert(reaction);
        }

        private void RemoveReaction(CommentReaction reaction)
        {
            _reactionRepository.Delete(reaction.Id);
        }

        private void ChangeReaction(CommentReaction reaction, ReactionType reactionType)
        {
            reaction.ChangeType(reactionType);
            _reactionRepository.Update(reaction);
        }

        private ForumDetailsDto MapToDetailsDto(Forum forum, long serviceProviderId)
        {
            return new ForumDetailsDto
            {
                Id = forum.Id,
                Title = forum.Title,
                Description = forum.Description,
                CreatorName = GetCreatorName(forum),
                CreationTime = forum.CreationTime,
                Status = GetForumStatusText(forum),
                CanClose = forum.CanCloseForum(serviceProviderId),
                Comments = forum.Comments.Select(comment => MapComment(comment, serviceProviderId)).ToList()
            };
        }

        private ForumCommentDto MapComment(ForumComment comment, long serviceProviderId)
        {
            return new ForumCommentDto
            {
                Id = comment.Id,
                AuthorName = $"{comment.Author.Name} {comment.Author.Surname}",
                AuthorCityName = comment.AuthorCity?.Name,
                Content = comment.Content,
                CreationTime = comment.CreationTime,
                LikeCount = comment.GetLikeCount(),
                DislikeCount = comment.GetDislikeCount(),
                CurrentUserLiked = HasReaction(comment, serviceProviderId, ReactionType.Like),
                CurrentUserDisliked = HasReaction(comment, serviceProviderId, ReactionType.Dislike)
            };
        }

        private string GetCreatorName(Forum forum)
        {
            return $"{forum.Creator.Name} {forum.Creator.Surname}";
        }

        private string GetForumStatusText(Forum forum)
        {
            return forum.Status == ForumStatus.Open ? "Otvoren" : "Zatvoren";
        }

        private bool HasReaction(ForumComment comment, long serviceProviderId, ReactionType reactionType)
        {
            return comment.Reactions.Any(reaction =>
                reaction.Author.Id == serviceProviderId && reaction.Type == reactionType);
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

        private ForumComment CreateReactionComment(long commentId, ServiceProvider serviceProvider)
        {
            Forum reactionForum = new Forum(0, serviceProvider, string.Empty, string.Empty, DateTime.Now, ForumStatus.Open);
            return new ForumComment(commentId, reactionForum, serviceProvider, null, string.Empty, DateTime.Now);
        }
    }
}
