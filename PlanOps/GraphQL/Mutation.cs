using MediatR;
using PlanOps.Domain.PlanAggregate;
using PlanOps.Application.Commands.CreatePlan;
using PlanOps.Application.Commands.AddStep;
using PlanOps.Application.Commands.UpdateStatus;
using PlanOps.GraphQL.Inputs;
using PlanOps.Application.Commands.DeletePlan;
using PlanOps.Application.Commands.DeleteStep;
using PlanOps.Application.Exceptions;

namespace PlanOps.GraphQL
{
    public class Mutation
    {
        private readonly IMediator _mediator;

        public Mutation(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task<Plan> CreatePlanAsync(CreatePlanInput input, CancellationToken cancellationToken)
        {
            var cmd = new CreatePlanCommand(input.Name);
            return _mediator.Send(cmd, cancellationToken);
        }

        public async Task<PlanStep> AddStepAsync(AddStepInput input, CancellationToken cancellationToken)
        {
            var cmd = new AddStepCommand(input.PlanId, input.Title, input.Description, input.Order);
            try
            {
                return await _mediator.Send(cmd, cancellationToken);
            }
            catch (NotFoundException ex)
            {
                throw new GraphQLException(ex.Message);
            }
        }

        public async Task<bool> UpdatePlanStatusAsync(UpdatePlanStatusInput input, CancellationToken cancellationToken)
        {
            var cmd = new UpdatePlanStatusCommand(input.PlanId, input.Status);
            try
            {
                return await _mediator.Send(cmd, cancellationToken);
            }
            catch (PlanOps.Application.Exceptions.NotFoundException ex)
            {
                throw new GraphQLException(ex.Message);
            }
            catch (PlanOps.Application.Exceptions.ValidationException ex)
            {
                throw new GraphQLException(ex.Message);
            }
        }

        public async Task<bool> UpdateStepStatusAsync(UpdateStepStatusInput input, CancellationToken cancellationToken)
        {
            var cmd = new UpdateStepStatusCommand(input.StepId, input.Status);
            try
            {
                await _mediator.Send(cmd, cancellationToken);
                return true;
            }
            catch (NotFoundException ex)
            {
                throw new GraphQLException(ex.Message);
            }
        }

        public async Task<bool> DeletePlanAsync(DeletePlanInput input, CancellationToken cancellationToken)
        {
            var cmd = new DeletePlanCommand(input.PlanId);
            try
            {
                await _mediator.Send(cmd, cancellationToken);
                return true;
            }
            catch (NotFoundException ex)
            {
                throw new GraphQLException(ex.Message);
            }
        }

        public async Task<bool> DeleteStepAsync(DeleteStepInput input, CancellationToken cancellationToken)
        {
            var cmd = new DeleteStepCommand(input.StepId);
            try
            {
                await _mediator.Send(cmd, cancellationToken);
                return true;
            }
            catch (NotFoundException ex)
            {
                throw new GraphQLException(ex.Message);
            }
        }
    }
}
