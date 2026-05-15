using System;

namespace CommunityHub.Application.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public class TransactionalAttribute : Attribute
    {
    }
}
