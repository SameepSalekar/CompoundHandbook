/*
IExternalPropertyClient defines the Infrastructure-level contract for
communicating with an external source of chemical-property information.
That information may come from an external chemical database, web service,
API, or another external data provider. However the rest of the Compound 
Handbook should not need to know exactly how communication with that external 
system occurs.

IExternalPropertyClient creates an abstraction around that communication.
The infrastructure architecture is basically separating the responsibilities.

The ExternalPropertyProviderAdapter is responsible for adapting the external
service's representation to the IChemicalPropertyProvider abstraction used by
the compound Compound Handbook.

IExternalPropertyClient is responsible only for the lower-level interaction
with that external property source.

This prevents networking or vendor-specific communication details from being
placed directly inside ExternalPropertyProviderAdapter.
*/

/*
IExternalPropertyClient is an interface. An interface defines a contract without defining the concrete communication
technology used to fulfill that contract. The client works with two Infrastructure data-transfer types, those
are ExternalPropertyRequest and ExternalPropertyResponse.

ExternalPropertyRequest represents the information that must be sent to the external property source.
ExternalPropertyResponse represents the information returned by that source.
This client remains at the external-service boundary and communicates using the external request/response representations.
A concrete implementation of this interface can later determine exactly how the request is transmitted and how the response is obtained.
*/

namespace CompoundHandbook.Infrastructure.PropertyData
{
    /* 
    IExternalPropertyClient defines the communication contract used by 
    ExternalPropertyProviderAdapter when contacting an external chemical-property source.
    */
    public interface IExternalPropertyClient
    {
        /*
        'Send' sends an ExternalPropertyRequest to the external property source
        and returns the corresponding ExternalPropertyResponse.

        The parameter is 'request' and the datatype is 'ExternalPropertyRequest'
        This object contains the external-service-oriented information needed to make 
        the property request.

        The return datatype is 'ExternalPropertyResponse'. The returned object contains 
        the response obtained from the external property source.

        Therefore: ExternalPropertyRequest -> Send() -> ExternalPropertyResponse

        The interface does not specify HOW Send() communicates with the external service.
        A future implementation could use HTTP or another communication without requiring the adapter
        to change.
        */
        ExternalPropertyResponse Send(ExternalPropertyRequest request);

    }
}