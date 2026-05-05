using Castle.DynamicProxy;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Reflection;

namespace CommunityHub.Application.Infrastructure.Interceptor
{
    public class TransactionInterceptor : IInterceptor
    {
        private readonly IUnitOfWork _uow;

        public TransactionInterceptor(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public void Intercept(IInvocation invocation)
        {
            var hasTransactionalAttribute = invocation.MethodInvocationTarget
                .GetCustomAttribute<TransactionalAttribute>(true) != null;

            if (!hasTransactionalAttribute)
            {
                invocation.Proceed(); 
            }
            else
            {
                _uow.ExecuteInTransaction(() =>
                {
                    invocation.Proceed(); 
                });
            }
        }
    }
}
