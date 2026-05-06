using Castle.DynamicProxy;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Reflection;
using System.Transactions;

namespace CommunityHub.Application.Infrastructure.Interceptor
{
    public class TransactionInterceptor : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            var hasTransactionalAttribute = invocation.MethodInvocationTarget
                .GetCustomAttribute<TransactionalAttribute>(true) != null;

            if (!hasTransactionalAttribute)
            {
                invocation.Proceed(); 
                return;
            }

            using (var scope = new TransactionScope(TransactionScopeOption.Required))
            {
                invocation.Proceed(); 
                scope.Complete();
            }
        }
    }
}
