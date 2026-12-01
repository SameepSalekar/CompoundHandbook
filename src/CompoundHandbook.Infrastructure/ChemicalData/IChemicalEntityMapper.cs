/*
IChemicalEntityMapper defines the contract for converting chemical data from an
external-data representation into a Compound Handbook Domain representation.
ExternalChemicalEntityDto class represents information arriving from an external 
data source or persistence system.

The Compound Handbook deliberately separates the two representations that are
ExternalChemicalEntityDto (which is mapping) and ChemicalEntity.

The purpose of IChemicalEntityMapper is to define the boundary between those
representations. The mapper receives external data and produces a ChemicalEntity 
that can be used by the rest of the Compound Handbook.

This separation prevents Infrastructure-specific data structures from leaking
directly into the Domain layer. An external database may later rename one of 
its fields, add provider-specific fields, change its identifier format,  or 
use a different persistence representation. Those changes should not require 
the Compound Handbook Domain model itself to change. Instead, the mapping 
implementation can absorb the differences between the external representation 
and the Domain representation.
*/

/*
IChemicalEntityMapper is an interface. An interface defines a contract rather than 
a concrete implementation. The interface says that any class that acts as a 
chemical-entity mapper must provide this operation. 

This interface does NOT explain exactly how the conversion occurs. It does not decide
which concrete ChemicalEntity subtype should be created, how FormulaText should be 
parsed, how identifiers should be constructed, how SMILES should be interpreted,
or how external fields should be validated. Those decisions belong to a concrete class 
that implements this interface.

This is another example of programming against an abstraction rather than depending
directly upon one specific implementation.
*/

using CompoundHandbook.Domain;

namespace CompoundHandbook.Infrastructure.ChemicalData 
{
    public interface IChemicalEntityMapper
    {
        /* 
        Map converts one external chemical-entity DTO into a Compound Handbook ChemicalEntity.
        The parameter is the dto that has the datatype of ExternalChemicalEntityDto.
        ChemicalEntity is the Domain-level abstraction representing a chemical entity inside
        the Compound Handbook.
        Because ChemicalEntity is an abstraction, a concrete implementation of this mapper can
        decide which appropriate ChemicalEntity subtype should ultimately be created from the 
        supplied external data. 
        */
        ChemicalEntity Map(ExternalChemicalEntityDto dto);
    }
}