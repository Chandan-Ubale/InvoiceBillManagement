using InvoiceBillManagement.Domain.Entities;

namespace InvoiceBillManagement.GraphQL.Subscription
{
    public class InvoiceSubscription
    {
        [Subscribe]
        [Topic("InvoiceCreated")]
        public Invoice OnInvoiceCreated([EventMessage] Invoice invoice) => invoice;
        [Subscribe]
        [Topic("InvoiceUpdated")]
        public Invoice OnInvoiceUpdateDone([EventMessage] Invoice invoice) => invoice;
        [Subscribe]
        [Topic("InvoiceDeleted")]
        public string onInvoiceDeleted([EventMessage] string InvoiceNumber) => InvoiceNumber;
    }
}
