using HotChocolate.Types;
using PlanOps.Application.ReadModels;

namespace PlanOps.GraphQL
{
    // GraphQL schema maps to read model types for stronger read/write separation
    public class PlanReadModelType : ObjectType<PlanReadModel>
    {
        protected override void Configure(IObjectTypeDescriptor<PlanReadModel> descriptor)
        {
            descriptor.Name("Plan");
            descriptor.Field(p => p.Id).Type<NonNullType<UuidType>>();
            descriptor.Field(p => p.Name).Type<NonNullType<StringType>>();
            descriptor.Field(p => p.Status).Type<NonNullType<StringType>>();
            descriptor.Field(p => p.CreatedAt).Type<NonNullType<DateTimeType>>();
            descriptor.Field(p => p.Steps).Type<ListType<PlanStepReadModelType>>();
        }
    }

    public class PlanStepReadModelType : ObjectType<PlanStepReadModel>
    {
        protected override void Configure(IObjectTypeDescriptor<PlanStepReadModel> descriptor)
        {
            descriptor.Name("PlanStep");
            descriptor.Field(s => s.Id).Type<NonNullType<UuidType>>();
            descriptor.Field(s => s.Title).Type<NonNullType<StringType>>();
            descriptor.Field(s => s.Description).Type<StringType>();
            descriptor.Field(s => s.Order).Type<NonNullType<IntType>>();
            descriptor.Field(s => s.Status).Type<NonNullType<StringType>>();
        }
    }
}
