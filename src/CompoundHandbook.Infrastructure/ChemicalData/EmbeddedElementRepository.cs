/*
EmbeddedElementRepository provides the Compound Handbook with a built-in source
of chemical-element information.

The Domain layer already contains the Element class.
However, the Element class itself does not determine where elemental data comes from.

IElementRepository defines the operations that the rest of the Compound Handbook
can use when elemental information is required.
EmbeddedElementRepository is one concrete implementation of that interface.

This implementation stores the periodic-table information directly inside the application.

Conceptually IElementRepository implements EmbeddedElementRepository.

This keeps the storage mechanism separate from the code that consumes elemental information.
A caller can therefore depend on IElementRepository without needing to know that
this particular implementation stores the element data directly in C# code.
*/

/*
This class uses several C#/.NET features.

(i)   IReadOnlyCollection<Element>
(ii)  List<Element>
(iii) LINQ's FirstOrDefault()
(iv)  Lambda expressions 

The class is sealed because this infrastructure implementation is intended to be
used directly rather than serving as a base class for additional repository
implementations.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using CompoundHandbook.DataContracts;
using CompoundHandbook.Domain;


namespace CompoundHandbook.Infrastructure.ChemicalData
{
    // EmbeddedElementRepository is a concrete implementation of IElementRepository.
    public sealed class EmbeddedElementRepository : IElementRepository 
    {
        // elements stores the complete collection of Element objects available through this repository.
        private readonly IReadOnlyCollection<Element> elements;

        /*
        The constructor initializes the repository.
        No arguments are required because all elemental data is embedded
        directly inside this class.
        CreateElements() constructs and returns the collection containing the periodic-table data.
        */
        public EmbeddedElementRepository()
        {
            elements = CreateElements();
        }

        // FindByAtomicNumber searches for an Element having the supplied atomic
        public Element? FindByAtomicNumber(int atomicNumber)
        {
            return elements.FirstOrDefault(element => element.AtomicNumber == atomicNumber);
        }

        // FindBySymbol searches for an Element using its chemical symbol.
        // StringComparison.OrdinalIgnoreCase makes the comparison case-insensitive.
        public Element? FindBySymbol(string symbol) 
        {
            return elements.FirstOrDefault(element => string.Equals(element.Symbol, symbol, StringComparison.OrdinalIgnoreCase));
        }

        // GetAll returns the complete embedded element collection.
        // The return type is IReadOnlyCollection<Element>, matching the contract declared by IElementRepository.
        public IReadOnlyCollection<Element> GetAll() 
        {
            return elements;
        }

        
        // CreateElements constructs the collection used by this repository.
        private static IReadOnlyCollection<Element> CreateElements() 
        {
            return new List<Element> 
            {
                new Element(1, "H", "Hydrogen", 1.008),
                new Element(2, "He", "Helium", 4.0026),

                new Element(3, "Li", "Lithium", 6.94),
                new Element(4, "Be", "Beryllium", 9.0122),
                new Element(5, "B", "Boron", 10.81),
                new Element(6, "C", "Carbon", 12.011),
                new Element(7, "N", "Nitrogen", 14.007),
                new Element(8, "O", "Oxygen", 15.999),
                new Element(9, "F", "Fluorine", 18.998),
                new Element(10, "Ne", "Neon", 20.180),

                new Element(11, "Na", "Sodium", 22.990),
                new Element(12, "Mg", "Magnesium", 24.305),
                new Element(13, "Al", "Aluminium", 26.982),
                new Element(14, "Si", "Silicon", 28.085),
                new Element(15, "P", "Phosphorus", 30.974),
                new Element(16, "S", "Sulfur", 32.06),
                new Element(17, "Cl", "Chlorine", 35.45),
                new Element(18, "Ar", "Argon", 39.948),

                new Element(19, "K", "Potassium", 39.098),
                new Element(20, "Ca", "Calcium", 40.078),
                new Element(21, "Sc", "Scandium", 44.956),
                new Element(22, "Ti", "Titanium", 47.867),
                new Element(23, "V", "Vanadium", 50.942),
                new Element(24, "Cr", "Chromium", 51.996),
                new Element(25, "Mn", "Manganese", 54.938),
                new Element(26, "Fe", "Iron", 55.845),
                new Element(27, "Co", "Cobalt", 58.933),
                new Element(28, "Ni", "Nickel", 58.693),
                new Element(29, "Cu", "Copper", 63.546),
                new Element(30, "Zn", "Zinc", 65.38),
                new Element(31, "Ga", "Gallium", 69.723),
                new Element(32, "Ge", "Germanium", 72.630),
                new Element(33, "As", "Arsenic", 74.922),
                new Element(34, "Se", "Selenium", 78.971),
                new Element(35, "Br", "Bromine", 79.904),
                new Element(36, "Kr", "Krypton", 83.798),

                new Element(37, "Rb", "Rubidium", 85.468),
                new Element(38, "Sr", "Strontium", 87.62),
                new Element(39, "Y", "Yttrium", 88.906),
                new Element(40, "Zr", "Zirconium", 91.224),
                new Element(41, "Nb", "Niobium", 92.906),
                new Element(42, "Mo", "Molybdenum", 95.95),
                new Element(43, "Tc", "Technetium", 98.0),
                new Element(44, "Ru", "Ruthenium", 101.07),
                new Element(45, "Rh", "Rhodium", 102.91),
                new Element(46, "Pd", "Palladium", 106.42),
                new Element(47, "Ag", "Silver", 107.87),
                new Element(48, "Cd", "Cadmium", 112.41),
                new Element(49, "In", "Indium", 114.82),
                new Element(50, "Sn", "Tin", 118.71),
                new Element(51, "Sb", "Antimony", 121.76),
                new Element(52, "Te", "Tellurium", 127.60),
                new Element(53, "I", "Iodine", 126.90),
                new Element(54, "Xe", "Xenon", 131.29),

                new Element(55, "Cs", "Cesium", 132.91),
                new Element(56, "Ba", "Barium", 137.33),

                new Element(57, "La", "Lanthanum", 138.91),
                new Element(58, "Ce", "Cerium", 140.12),
                new Element(59, "Pr", "Praseodymium", 140.91),
                new Element(60, "Nd", "Neodymium", 144.24),
                new Element(61, "Pm", "Promethium", 145.00),
                new Element(62, "Sm", "Samarium", 150.36),
                new Element(63, "Eu", "Europium", 151.96),
                new Element(64, "Gd", "Gadolinium", 157.25),
                new Element(65, "Tb", "Terbium", 158.93),
                new Element(66, "Dy", "Dysprosium", 162.50),
                new Element(67, "Ho", "Holmium", 164.93),
                new Element(68, "Er", "Erbium", 167.26),
                new Element(69, "Tm", "Thulium", 168.93),
                new Element(70, "Yb", "Ytterbium", 173.05),
                new Element(71, "Lu", "Lutetium", 174.97),

                new Element(72, "Hf", "Hafnium", 178.49),
                new Element(73, "Ta", "Tantalum", 180.95),
                new Element(74, "W", "Tungsten", 183.84),
                new Element(75, "Re", "Rhenium", 186.21),
                new Element(76, "Os", "Osmium", 190.23),
                new Element(77, "Ir", "Iridium", 192.22),
                new Element(78, "Pt", "Platinum", 195.08),
                new Element(79, "Au", "Gold", 196.97),
                new Element(80, "Hg", "Mercury", 200.59),
                new Element(81, "Tl", "Thallium", 204.38),
                new Element(82, "Pb", "Lead", 207.20),
                new Element(83, "Bi", "Bismuth", 208.98),
                new Element(84, "Po", "Polonium", 209.00),
                new Element(85, "At", "Astatine", 210.00),
                new Element(86, "Rn", "Radon", 222.00),

                new Element(87, "Fr", "Francium", 223.00),
                new Element(88, "Ra", "Radium", 226.03),

                new Element(89, "Ac", "Actinium", 227.03),
                new Element(90, "Th", "Thorium", 232.04),
                new Element(91, "Pa", "Protactinium", 231.04),
                new Element(92, "U", "Uranium", 238.03),
                new Element(93, "Np", "Neptunium", 237.00),
                new Element(94, "Pu", "Plutonium", 244.00),
                new Element(95, "Am", "Americium", 243.00),
                new Element(96, "Cm", "Curium", 247.00),
                new Element(97, "Bk", "Berkelium", 247.00),
                new Element(98, "Cf", "Californium", 251.00),
                new Element(99, "Es", "Einsteinium", 252.00),
                new Element(100, "Fm", "Fermium", 257.00),
                new Element(101, "Md", "Mendelevium", 258.00),
                new Element(102, "No", "Nobelium", 259.00),
                new Element(103, "Lr", "Lawrencium", 262.00),

                new Element(104, "Rf", "Rutherfordium", 267.00),
                new Element(105, "Db", "Dubnium", 270.00),
                new Element(106, "Sg", "Seaborgium", 271.00),
                new Element(107, "Bh", "Bohrium", 270.00),
                new Element(108, "Hs", "Hassium", 277.00),
                new Element(109, "Mt", "Meitnerium", 278.00),
                new Element(110, "Ds", "Darmstadtium", 281.00),
                new Element(111, "Rg", "Roentgenium", 282.00),
                new Element(112, "Cn", "Copernicium", 285.00),
                new Element(113, "Nh", "Nihonium", 286.00),
                new Element(114, "Fl", "Flerovium", 289.00),
                new Element(115, "Mc", "Moscovium", 290.00),
                new Element(116, "Lv", "Livermorium", 293.00),
                new Element(117, "Ts", "Tennessine", 294.00),
                new Element(118, "Og", "Oganesson", 294.00)
            };
        }


    }
}