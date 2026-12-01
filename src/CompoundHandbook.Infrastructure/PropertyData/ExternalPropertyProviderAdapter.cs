/*
ExternalPropertyProviderAdapter connects the Compound Handbook's property
provider abstraction to an external chemical-property service.

The Compound Handbook already defines 'IChemicalPropertyProvider'
in the DataContracts layer.

That interface represents the operation needed by the rest of the application,
which is 'PropertyRetrievalResult GetProperties(PropertyQuery query)'

However, an external property source does not directly operate on the
Compound Handbook's PropertyQuery abstraction. Instead, the Infrastructure 
layer contains ExternalPropertyRequest, IExternalPropertyClient, and 
ExternalPropertyResponse.

The architectural flow will look like:
PropertyQuery -> ExternalPropertyProviderAdapter -(creates)->
ExternalPropertyRequest -(sends through)-> IExternalPropertyClient
-(returns)-> ExternalPropertyResponse -(translated by)-> 
ExternalPropertyProviderAdapter -> PropertyRetrievalResult

This is an example of the Adapter design pattern.
The rest of the Compound Handbook depends on IChemicalPropertyProvider
rather than directly depending on a particular external API.

Therefore, the external provider can later be changed without forcing the
higher-level calculation or application code to know how that external
service communicates.
*/

/*
This class provides a concrete Infrastructure implementation of the
IChemicalPropertyProvider contract.

The adapter receives IExternalPropertyClient through its constructor.
The adapter therefore does not create or configure the external client itself.
PropertyQuery belongs to the Compound Handbook-facing property abstraction.
ExternalPropertyRequest and ExternalPropertyResponse belong to the Infrastructure
external-service boundary. The adapter translates between these two sides.

PropertyQuery contains RequestedKinds which is a collection of ExperimentalPropertyKind
values. Therefore, one PropertyQuery may request several properties. The adapter loops 
through those requested kinds and creates one ExternalPropertyRequest for each requested property.

Each successful ExternalPropertyResponse contributes an ExperimentalProperty to the collection 
returned through PropertyRetrievalResult.

ExternalPropertyProviderAdapter does NOT implements HTTP communication, deserializes JSON,
manages API authentication, stores cached values, determines cache freshness, or calculate
chemical properties. Because these responsibilities do not belong to this class. Its core
responsibility is adaptation.
*/

using System.Collections.Generic;
using CompoundHandbook.DataContracts;
using CompoundHandbook.Domain;

namespace CompoundHandbook.Infrastructure.PropertyData
{
    /*
    ExternalPropertyProviderAdapter adapts IExternalPropertyClient to the
    IChemicalPropertyProvider contract used by the rest of the Compound Handbook
    */
    public sealed class ExternalPropertyProviderAdapter : IChemicalPropertyProvider 
    {
        /*
        externalPropertyClient represents the lower-level Infrastructure
        component responsible for communicating with the external
        chemical-property source.
        The adapter depends on the interface rather than on a specific client
        implementation.
        */
        private readonly IExternalPropertyClient externalPropertyClient;

        /*
        The constructor receives the external-property client through
        dependency injection.
        This keeps creation and configuration of the concrete external client
        outside this adapter.
        */
        public ExternalPropertyProviderAdapter(IExternalPropertyClient externalPropertyClient)
        {
            // Store the supplied client so that GetProperties() can use it when  property information is requested.
            this.externalPropertyClient = externalPropertyClient;
        }

        /*
        GetProperties implements IChemicalPropertyProvider. It receives a PropertyQuery describing
        which ChemicalEntity is being examined and which ExperimentalPropertyKind values are requested.
        The method translates each requested property into an ExternalPropertyRequest, sends that request 
        through IExternalPropertyClient, and collects the successful properties.
        */
        public PropertyRetrievalResult GetProperties(PropertyQuery query)
        {
            // Create a collection that will contain the ExperimentalProperty objects successfully retrieved from the external provider.
            List<ExperimentalKind> properties = new List<ExperimentalKind>();

            /*
            Create a collection for informational or failure messages returned
            while individual property requests are processed.
            One PropertyQuery can request multiple property kinds, so one
            property may succeed while another may fail.
            */
            List<string> messages = new List<string>();

            // Process every ExperimentalPropertyKind requested by the caller.
            // Each kind becomes an individual ExternalPropertyRequest.
            foreach (ExperimentalPropertyKind propertyKind in query.RequestedKinds) 
            {
                /* 
                Translate the Compound Handbook-facing PropertyQuery into the Infrastructure
                request expected by IExternalPropertyClient. The request identifies the
                chemical entity and the particular experimental property.
                */ 
                ExternalPropertyRequest request = new ExternalPropertyRequest(query.Entity.Id, propertyKind);

                /*
                Send the request through the external-property client. The adapter does not know whether the 
                concrete client uses HTTP, REST, JSON, XML, or a vendor SDK.
                Those details remain hidden behind IExternalPropertyClient.
                */
                ExternalPropertyResponse response = externalPropertyClient.Send(request);

                // If the external request succeeded and produced a property, include that ExperimentalProperty in the result collection.
                if (response.Success && response.Property != null)
                {
                    properties.Add(response.Property);
                }
                else
                {
                    /*
                    If the request did not produce a usable property, preserve
                    the response message.
                    This allows the caller to receive useful information about
                    properties that could not be retrieved.
                    */
                    if (!string.IsNullOrWhiteSpace(response.Message))
                    {
                        messages.Add(response.Message);
                    }
                }
            }

            /*
            Convert the collected external-provider information into the 
            PropertyRetrievalResult required by IChemicalPropertyProvider.
            This is the final adaptation step where external responses -> Compound Handbook result
            */
            return new PropertyRetrievalResult(properties, messages);
        }
    }
}