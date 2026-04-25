using HotChocolate.Subscriptions;
using HotChocolate;
using HotChocolate.Execution;
using PlanOps.Application.ReadModels;

namespace PlanOps.GraphQL
{
    public class Subscription
    {
        // The Subscribe method returns an ISourceStream for the topic.
        // The OnPlanUpdatedAsync resolver receives the published message as [EventMessage].
        [Subscribe(With = nameof(SubscribeToPlan))]
        public IAsyncEnumerable<PlanReadModel> OnPlanUpdatedAsync([EventMessage] PlanReadModel readModel)
        {
            // Convert single messages into an async stream for the client.
            return AsyncEnumerable.Repeat(readModel, 1);
        }

        public ValueTask<ISourceStream<PlanReadModel>> SubscribeToPlan(Guid planId, [Service] ITopicEventReceiver receiver)
        {
            var topic = $"PlanUpdated_{planId}";
            return receiver.SubscribeAsync<PlanReadModel>(topic);
        }
    }
}
