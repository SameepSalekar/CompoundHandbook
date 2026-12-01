/*
ExternalPropertyResponse represents the information returned from an external
chemical-property source.

The external commmunication flow looks like the following:
ExternalPropertyProviderAdapter -(creates)-> ExternalPropertyRequest -(sends through)->
IExternalPropertyClient -(returns)-> ExternalPropertyResponse -(interpreted by)->
ExternalPropertyProviderAdapter

ExternalPropertyResponse therefore belongs at the Infrastructure boundary.
Its purpose is to carry the result obtained from the external property source
back to ExternalPropertyProviderAdapter.

The response stores 'Success', 'Property', 'ProviderKey', 'Message'.
Success indicates whether the external property request succeeded or not.
Property contains the experimental chemical property returned by the external
source when the request succeeds. ProviderKey identifies the external provider 
that supplied the information. Message carries additional information about the 
result, particularly when the external request does not succeed.

This class is not going to decide how the failures are supposed to be handled.
Later Infrastructure components, including the resilience model, can represent certain
specific failures like 'Timeout', 'Unavailable', 'RateLimited', 'InvalidResponse' or
'AuthenticationFailure'.

ExternalPropertyResponse simply represents the response obtained through the 
external-property client boundary.
*/

/*
ExternalPropertyResponse is an immutable data-transfer object. It's properties are read-only
properties. Therefore, the response is established when the object is constructed and
cannot later be modified through public property setters.
The class deliberately contains no networking logic. It does not send HTTP requests,
deserializes JSON, accesses the property cache, determines the cache freshness, resolves
the chemical entities, or decides the application behavior,
as they are the responsibilites belonging to the other components.
*/

using CompoundHandbook.Domain;

namespace CompoundHandbook.Infrastructure.PropertyData
{
    
    // ExternalPropertyResponse represents the result returned through IExternalPropertyClient after an external chemical-property request.
    public sealed class ExternalPropertyResponse
    {
        public bool Success { get; }

        /*
        Property contains the experimental property returned by the external source.
        ExperimentalProperty belongs to the Domain layer and represents experimental chemical-property information.
        When Success is false, Property may be null because no usable experimental property was returned.
        */
        public ExperimentalKind? Property { get; }

        // ProviderKey identifies the external property provider associated with this response.
        // Properties originating from different external providers can remain distinguishable.
        public string ProviderKey { get; }

        /*
        Message contains additional information returned by or associated with the external-property operation.
        For a successful response, it may contain informational text.
        For an unsuccessful response, it may explain why no usable property was returned.
        */
        public string Message { get; }

        // The constructor creates a complete ExternalPropertyResponse.
        public ExternalPropertyResponse(bool success, ExperimentalKind? property, string providerKey, string message)
        {
            // Store the success state of the external request.
            Success = success;

            // Store the experimental property returned by the provider.
            Property = property;

            // Store the identifier of the provider associated with this response.
            ProviderKey = providerKey;

            // Store any additional information associated with the response.
            Message = message;
        }
    }
}