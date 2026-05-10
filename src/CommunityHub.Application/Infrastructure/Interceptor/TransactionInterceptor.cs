using Castle.DynamicProxy;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Infrastructure.Session;
using System.Reflection;
using System.Transactions;

namespace CommunityHub.Application.Infrastructure.Interceptor
{
    public class TransactionInterceptor : IInterceptor
    {

        private readonly IDbSession _session;

        public TransactionInterceptor(IDbSession session)
        {
            _session = session;
        }

        public void Intercept(IInvocation invocation)
        {
            var hasTransactionalAttribute = invocation.MethodInvocationTarget?
                .GetCustomAttribute<TransactionalAttribute>(true) != null;

            using (_session)
            {
                if (hasTransactionalAttribute)
                {
                    using (var scope = new TransactionScope(TransactionScopeOption.Required))
                    {
                        invocation.Proceed();
                        scope.Complete();
                    }
                }
                else
                {
                    invocation.Proceed();
                }
            }
        }
    }
}
