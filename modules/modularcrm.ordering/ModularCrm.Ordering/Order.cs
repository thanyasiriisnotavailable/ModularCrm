using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace ModularCrm.Ordering
{
    public class Order : CreationAuditedAggregateRoot<Guid>
    {
        public Guid ProductId { get; set; }
        public string CustomerName { get; set; }
        public OrderState State { get; set; }
    }
}
