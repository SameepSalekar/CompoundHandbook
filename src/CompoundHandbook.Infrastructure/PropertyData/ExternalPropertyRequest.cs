/*
ExternalPropertyRequest represents a request that will be sent from the
Compound Handbook Infrastructure layer to an external chemical-property source.

The Domain and DataContracts layers already describe chemical entities and
experimental-property kinds using Compound Handbook's own types.
However, communication with an external service should occur through a clearly
defined Infrastructure boundary.

ExternalPropertyRequest provides the request model for that boundary.

Relationship looks like the following:
Compound Handbook -> ExternalPropertyProviderAdapter -(creates)-> ExternalPropertyRequest -(sends through)-> IExternalPropertyClient -> External property source

The request needs to answer two fundamental questions:
1) Which chemical entity are we asking about?
2) Which experimental property are we requesting?
Due to this reason, the request stores EntityId and PropertyKind
EntityId identifies the chemical entity. PropertyKind identifies the 
type of experimental property being requested. The request deliberately 
does not contain networking details because they belong to a future concrete
IExternalPropertyClient rather than to this request model.
*/

/*
ExternalPropertyRequest is implemented as a small immutable data-transfer object.
The class contains two read-only properties, therefore, their values can be read 
after construction but cannot be directly reassigned by code outside the class.
*/

using CompoundHandbook.Domain;

namespace CompoundHandbook.Infrastructure.PropertyData
{
    // ExternalPropertyRequest represents the information required when requesting one experimental property from an external chemical-property source.
    public sealed class ExternalPropertyRequest
    {
        /*
        EntityId identifies the ChemicalEntity whose experimental property is being requested.
        The datatype is string because the Compound Handbook identifies its chemical entities 
        using textual identifiers.
        The request stores only the identifier rather than the complete ChemicalEntity object because 
        this object belongs at the external service boundary.
        */
        public string EntityId { get; }

        /*
        PropertyKind identifies which type of experimental property should be requested.
        ExperimentalPropertyKind is an enum from the Domain layer. Therefore, the external-property 
        request can distinguish between different property requests for the same chemical entity.
        */
        public ExperimentalPropertyKind PropertyKind { get; }

        // The constructor creates a complete ExternalPropertyRequest.
        public ExternalPropertyRequest(string entityId, ExperimentalPropertyKind propertyKind)
        {
            // Store the supplied chemical-entity identifier.
            EntityId = entityId;

            // Store the requested experimental-property kind.
            PropertyKind = propertyKind;
        }
    }
}