PlanOps - Readme

Overview

This project is a small backend service to manage Plans and their Steps using DDD, CQRS, MediatR, HotChocolate GraphQL, and SQLite.

Key features
- Create plans and steps
- Update status of plans and steps
- Delete a single step
- Delete a plan (cascades and deletes its steps)
- Query plans (read models/projections)
- Real-time updates via GraphQL subscriptions (per-plan topics)

Important behaviors and validations
- A plan can be marked as `Done` only when ALL its steps are either `Done` or `Cancelled`.
  - The `UpdatePlanStatus` command enforces this validation and returns a boolean indicating success.
  - If validation fails (there are steps not `Done` or `Cancelled`), the plan status is not changed and the error message will be displayed.
- Deleting a plan removes its steps from the database (EF Core cascade delete is configured in `PlanDbContext`).
- Deleting a single step removes only that step and publishes the updated plan read model to subscribers.
- Updating a step's status or deleting a step also triggers an update to the parent plan's read model, so subscribers will see the latest state.
- All write operations (create/update/delete) publish the updated plan read model to a topic named `PlanUpdated_{planId}`. Clients can subscribe to this topic to receive real-time updates for that specific plan.
- Updating a step's status to Inprogress will be automatically update the Plan status to InProgress if it is not already Inprogress. This ensures that the plan status reflects the progress of its steps.
- All commmands will validate whether the plan or step exists before performing the operation. If the target entity does not exist, the command will return an error message indicating that the specified plan or step was not found.
Architecture

- Domain models: `Plan`, `PlanStep` (entities) live in `Domain/PlanAggregate`.
- Commands (write side): Located under `Application/Commands`. Implemented as MediatR `IRequest` records. Handlers perform DB writes and publish read-model projections to HotChocolate topics.
  - Notable commands added: `DeletePlanCommand`, `DeleteStepCommand`.
  - `UpdatePlanStatusCommand` now returns `bool` to indicate whether the status change succeeded.
- Queries (read side): Located under `Application/Queries`. Implemented as MediatR `IRequest` returning read models (`PlanReadModel`). Handlers return read projections mapped from EF Core entities.
- Read models: `Application/ReadModels` contains `PlanReadModel` and `PlanStepReadModel` used by GraphQL queries and subscriptions.
- GraphQL: HotChocolate schema lives in `GraphQL` folder. Query/Mutation types dispatch to MediatR. Subscription subscribes to per-plan topics using `ITopicEventReceiver`.

Database

- EF Core with SQLite (`PlanDbContext`). The DB file is created automatically on startup (`planops.db`).
- Cascade delete configured: `modelBuilder.Entity<Plan>().HasMany(p => p.Steps).WithOne().HasForeignKey(s => s.PlanId).OnDelete(DeleteBehavior.Cascade);`

Subscriptions and real-time updates

- When a write occurs (create plan, add step, update status, delete step, delete plan), handlers publish a `PlanReadModel` projection to topic: `PlanUpdated_{planId}` using `ITopicEventSender`.
- The GraphQL subscription field `OnPlanUpdatedAsync` accepts a `planId` and subscribes to the same topic via `ITopicEventReceiver.SubscribeAsync<PlanReadModel>(topic)`.

How to run

1. Build and run the API (PowerShell):
   dotnet build
   dotnet run --project PlanOps

2. Open GraphQL endpoint (development):
   - By default GraphQL endpoint is at https://localhost:5001/graphql or http://localhost:5000/graphql (check console logs).
   - Use Banana Cake Pop or GraphiQL to run queries/mutations/subscriptions.

Examples

- Create a plan (mutation):

mutation{
  createPlan(input:  {
     name: "Plan A"
  }){
    id
    name
    status
  }
}

- Add a step (mutation):

mutation{
  addStep(input:  {
     title: "Step 1",
     description:  "Step 1 desc",
     order: 1,
     planId: "<Plan ID>"
  }){
    planId
    id
    title
    status
  }
}

- Update step status (mutation):

mutation{
  updateStepStatus(input:  {
     stepId: "<Step Id>",
     status:  DONE
  })
}

- Update plan status (mutation):
  
*Returns boolean: true when update succeeds or error message when validation fails (e.g. not all steps Done/Cancelled)*

mutation{
  updatePlanStatus(input:  {
     planId:   "<Plan ID>",
     status: DONE
  })
}

- Delete a single step (mutation):

mutation{
 deleteStep(input:  {
    stepId:  "<Step ID>"
 })
}

- Delete a plan (mutation):

mutation{
  deletePlan(input:  {
     planId: "<Plan ID>"
  })
}

- Query a plan (read model):

query{
  plan(id: "<Plan ID>"){
    id
    name
    status
    steps{id  title  order  status }
  }
}

- Query all plans (read model):

query{
  allPlans{
    id
    name
    status
    steps{id  title  order  status }
  }
}

- Subscribe to plan updates (subscription):
- 
subscription{
  onPlanUpdated(planId: "<Plan ID>"){
    id
    name
    status
    steps{id  title  order  status }
  }
}


Notes

- Subscriptions are per-plan topics. Use the plan id to subscribe only to relevant updates.
- Handlers publish read-model projections; read side queries return the same projections for consistent client shape.
