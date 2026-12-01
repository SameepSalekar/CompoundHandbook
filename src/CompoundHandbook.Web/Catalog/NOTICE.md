# Bundled chemical catalog

Structure records are adapted from the [ChEBI three-star lite SDF export](https://ftp.ebi.ac.uk/pub/databases/chebi/SDF/chebi_lite_3_stars.sdf.gz) from EMBL-EBI, distributed under the Creative Commons Attribution 4.0 International license accompanying the export. The snapshot downloaded on 2026-11-23 has SHA-256 `beeb452b401d9a4ad9890c7aab527c03ae1b06c0e1d1ba36ea79d972d2b9f09a`.

The import filters to connected three-star structures with at most 12 heavy atoms and supported atom and bond representations. It excludes macromolecular records, isotopes, radicals, and query atoms. It uses RDKit to make hydrogens explicit, generate canonical SMILES and standard InChI, and convert representable aromatic systems to single and double bond orders for drawing. ChEBI names and IDs are retained.

Experimental observations come from the [NIST Chemistry WebBook](https://webbook.nist.gov/chemistry/) and are attributed separately in the data and interface. They are outside the ChEBI license notice. The measurement file identifies the compound, reported value, unit, conditions or method, and source page.

The distributed catalog also includes five individually sourced records: sodium chloride,
diamond, elemental iron, polyethylene and human insulin. Each records its source URL.
Human insulin is a composition-only protein record. The supplemented phase-change
values come from the ChemBook phase-change table, which credits NIST Chemistry WebBook.
These additional records and measurements are supplementary data outside the ChEBI SDF import.
