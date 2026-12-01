
/*
Program.cs serves as the composition root of the Compound Handbook
ASP.NET Core web application.

A composition root is the location where the concrete implementations
used by an application are selected, registered, and connected to
the interfaces upon which other components depend.

The Compound Handbook architecture separates its responsibilities
into several modules.

These modules include chemical parsing, validation, entity resolution,
classification, calculations, structure generation, property caching,
and application use cases.

Many classes within these modules depend on interfaces rather than
directly constructing their required implementations.

For example, AnalyzeChemicalUseCase depends on abstractions such as
IChemicalFormulaValidator, IChemicalEntityResolver,
IChemicalEntityValidator, IChemicalEntityClassifier,
IMolecularFormulaGenerator, IMolarMassCalculator,
and IPercentCompositionCalculator.

Similarly, StructureGenerationService depends on interfaces
representing the Lewis, condensed, and skeletal structure generators,
together with molecular-graph validation and validation decisions.

These application components do not need to know how their
dependencies are constructed.

Instead, ASP.NET Core provides a dependency-injection container
that can create objects and supply their required dependencies.

Dependency injection is a software design technique in which
a component receives the objects it depends upon from an external
source rather than constructing those objects itself.

This reduces direct coupling between application components
and their concrete implementations.

For example, a class depending on IChemicalFormulaValidator
does not need to construct ChemicalFormulaValidator.

Program.cs registers ChemicalFormulaValidator as the implementation
that should be supplied when IChemicalFormulaValidator is requested.

This allows the rest of the application to depend on the
validation contract rather than a specific implementation.

The dependency-injection container uses these registrations
to construct the object graph required by application workflows.

An object graph is the collection of objects and their
dependencies connected together during application execution.

Program.cs therefore acts as the outermost assembly point
for the Compound Handbook web application.

The startup process begins by creating a WebApplicationBuilder.

WebApplication.CreateBuilder(args) initializes the ASP.NET Core
application builder using the supplied command-line arguments.

The builder provides access to configuration, logging,
environment information, and dependency-injection services.

The Services property exposes IServiceCollection.

IServiceCollection stores the service registrations used
by the dependency-injection container.

Each registration describes which implementation should
be provided for a particular service type.

ASP.NET Core supports several dependency-injection lifetimes.

A Singleton service normally uses one shared instance
throughout the lifetime of the application.

A Scoped service normally uses one instance within
each dependency-injection scope.

For ordinary ASP.NET Core web requests, a scope is typically
created for each incoming HTTP request.

A Transient service receives a new instance whenever
the container constructs or resolves that service.

The current Compound Handbook application registers most
application workflow services using the Scoped lifetime.

This is appropriate for components participating
in request-level chemical-analysis operations.

Reference repositories and shared in-memory caches
may instead use the Singleton lifetime.

For example, EmbeddedElementRepository contains reference
information about chemical elements.

Because this information is shared across requests,
the repository is registered as a Singleton.

MemoryChemicalPropertyCache is also registered as a Singleton.

This allows cached chemical-property entries to remain
available across individual HTTP requests while
the application process continues running.

CacheFreshnessPolicy is registered as a Singleton because
it performs a stateless expiration-time comparison.

The application also registers multiple implementations
of IChemicalClassificationRule.

OrganicClassificationRule and InorganicClassificationRule
are registered independently.

ASP.NET Core can supply these registered implementations
as a collection when another component requests
IEnumerable<IChemicalClassificationRule>.

This allows ChemicalEntityClassifier to evaluate
multiple classification rules without constructing
or selecting them directly.

The application registers the current implementations
of chemical parsing, validation, resolution, calculations,
structure generation, and application use cases.

These registrations allow ASP.NET Core to construct
application workflows using constructor injection.

However, the Compound Handbook architecture also contains
abstractions representing external integration boundaries.

Examples include IExternalPropertyClient and the external
chemical toolkit implementation associated with
IChemicalStructureToolkit.

The current architecture has not yet selected a real
external chemical-property provider or cheminformatics toolkit.

Program.cs therefore does not invent concrete integrations
merely to make the dependency-injection configuration
appear complete.

Those integrations should be registered when actual
implementations have been selected and developed.

Consequently, the registrations in this file do not guarantee
that every application workflow can already be resolved
and executed successfully.

Some workflows may still require additional infrastructure
implementations or configuration.

After registering services, Program.cs builds the web application.

The resulting WebApplication is configured with middleware.

Middleware consists of components that participate
in processing incoming HTTP requests and outgoing responses.

The current pipeline configures production exception handling,
HTTP Strict Transport Security, HTTPS redirection,
static-file serving, routing, and authorization.

The application also maps Razor Pages into the endpoint
routing system.

Finally, app.Run() starts the ASP.NET Core application
and begins processing incoming HTTP requests.

The file also declares a public partial Program class.

This declaration makes the generated top-level Program type
accessible to ASP.NET Core integration tests.

For example, WebApplicationFactory<Program> can use this
type to construct a test host for the web application.

Program.cs performs the following operations:
(i)   Create the ASP.NET Core WebApplicationBuilder.
(ii)  Register Razor Pages services.
(iii) Register element-data and parsing services.
(iv)  Register validation and resolution services.
(v)   Register classification rules and applicability policies.
(vi)  Register chemical calculation services.
(vii) Register molecular structure-generation services.
(viii) Register property-cache services.
(ix)  Register application use cases.
(x)   Build the WebApplication.
(xi)  Configure the HTTP request pipeline.
(xii) Map Razor Pages endpoints.
(xiii) Start the web application.

The file does not implement chemical calculations,
classification algorithms, or structure-generation logic.

Its responsibility is to assemble the application's
existing components and configure the web host.
*/

/*
ASP.NET Core provides a built-in dependency-injection system.

The dependency-injection system uses IServiceCollection
to record service registrations during application startup.

Registrations can associate an interface with a concrete
implementation or register a concrete class directly.

For example, AddScoped<IChemicalFormulaValidator,
ChemicalFormulaValidator>() associates the validation
interface with its concrete implementation.

When another registered service requires
IChemicalFormulaValidator through its constructor,
the container can create ChemicalFormulaValidator
and supply it to the requesting component.

The container can also resolve dependencies required
by ChemicalFormulaValidator when those dependencies
have been registered appropriately.

This process is commonly called constructor injection.

The AddSingleton method registers a service whose
instance is normally shared for the application's lifetime.

The AddScoped method registers a service whose instance
is shared within a dependency-injection scope.

The AddTransient method registers a service that is
created whenever the container requests a new instance.

Service lifetimes must be selected carefully.

For example, a Singleton service should not directly
capture an ordinary Scoped dependency because the
Scoped object's intended lifetime would be violated.

Shared Singleton services must also be safe for
concurrent use when multiple HTTP requests access them.

The current registrations preserve the lifetimes
selected for the Compound Handbook architecture.

The WebApplicationBuilder collects service registrations
before the application is built.

Calling builder.Build() creates the WebApplication
and finalizes the service configuration.

After the application has been built, middleware
is configured using methods on WebApplication.

The order of middleware can affect how requests
are processed.

For example, exception handling is configured
before the main request-processing components.

HTTPS redirection is configured before static-file
serving and endpoint routing.

Routing identifies the endpoint associated
with an incoming request.

Authorization middleware can enforce access
requirements associated with endpoints.

MapRazorPages registers Razor Pages endpoints
with the application's routing system.

Run starts the web host and normally remains active
until the application is shut down.

Because this file uses top-level statements,
the C# compiler generates the application's
entry-point Program type automatically.

The additional public partial Program declaration
makes that type accessible to other assemblies,
including the integration-test project.

This class does not contain application logic.

It exists to support the web application's
startup and testing infrastructure.
*/

using CompoundHandbook.Application;
using CompoundHandbook.Calculations;
using CompoundHandbook.Classification;
using CompoundHandbook.DataContracts;
using CompoundHandbook.Infrastructure.ChemicalData;
using CompoundHandbook.Infrastructure.PropertyData;
using CompoundHandbook.Infrastructure.OCSR;
using CompoundHandbook.Parsing;
using CompoundHandbook.Resolution;
using CompoundHandbook.StructureGeneration;
using CompoundHandbook.Validation;

/*
Create the ASP.NET Core WebApplicationBuilder.

WebApplication.CreateBuilder(args) initializes the
application builder using the supplied command-line arguments.

The builder provides access to the application's
configuration, logging, hosting environment,
and dependency-injection services.

The resulting WebApplicationBuilder is stored
in the local variable named builder.

Service registrations are added to builder.Services
before the application is built.
*/
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

/*
Register the services required by ASP.NET Core Razor Pages.

Razor Pages provides a page-oriented programming model
for building server-rendered web applications.

AddRazorPages() registers the framework services
needed to discover, construct, and execute Razor Pages.

These services support the Compound Handbook
web-interface layer.

The actual Compound Handbook page is planned
for Day 39.

Registering Razor Pages now prepares the application
to host that interface when it is introduced.
*/
builder.Services.AddRazorPages();

/*
Register the chemical-element reference repository.

ChemicalFormulaParser requires information about
chemical elements when interpreting formulas.

IElementRepository defines the abstraction used
to access element information.

EmbeddedElementRepository provides the current
built-in implementation of that abstraction.

The registration associates IElementRepository
with EmbeddedElementRepository.

AddSingleton registers the repository with
the Singleton lifetime.

This means the application normally shares
one repository instance across HTTP requests.

A shared instance is appropriate because
the repository contains reference element data
rather than request-specific workflow state.

The dependency-injection container can supply
this repository whenever another service
requests IElementRepository.
*/
builder.Services.AddSingleton<IElementRepository, EmbeddedElementRepository>();

/*
Register ChemicalFormulaParser as a concrete service.

ChemicalFormulaParser is responsible for interpreting
chemical formula text.

The parser receives IElementRepository through
its constructor.

Because IElementRepository has already been registered,
the dependency-injection container can supply
EmbeddedElementRepository when constructing the parser.

AddScoped registers ChemicalFormulaParser with
the Scoped lifetime.

Within an ordinary HTTP request, the same scoped
parser instance can be reused when requested
through the same dependency-injection scope.

This registration uses the concrete class directly
rather than associating it with a separate interface.
*/
builder.Services.AddSingleton<ChemicalFormulaParser>();

/*
Register ChemicalFormulaValidator as the implementation
of IChemicalFormulaValidator.

IChemicalFormulaValidator defines the contract used
to validate ChemicalFormula objects.

ChemicalFormulaValidator provides the concrete
validation behavior.

The registration allows application components
to request IChemicalFormulaValidator without
constructing ChemicalFormulaValidator themselves.

AddScoped assigns the validator a Scoped lifetime.
*/
builder.Services.AddScoped<IChemicalFormulaValidator, ChemicalFormulaValidator>();

/*
Register ChemicalEntityValidator as the implementation
of IChemicalEntityValidator.

IChemicalEntityValidator defines the contract used
to validate ChemicalEntity objects.

ChemicalEntityValidator provides the concrete
implementation of that validation contract.

The registration keeps callers dependent
on the interface rather than the implementation.

The validator is registered with a Scoped lifetime.
*/
builder.Services.AddScoped<IChemicalEntityValidator, ChemicalEntityValidator>();

/*
Register MolecularGraphValidator as the implementation
of IMolecularGraphValidator.

IMolecularGraphValidator defines the contract
for validating molecular graph information.

MolecularGraphValidator performs the concrete
molecular-graph validation.

StructureGenerationService depends on this interface
when coordinating molecular structure generation.

The registration allows the container to supply
MolecularGraphValidator when the interface is requested.

The validator uses the Scoped lifetime.
*/
builder.Services.AddScoped<IMolecularGraphValidator, MolecularGraphValidator>();

/*
Register ValidationDecisionPolicy as the implementation
of IValidationDecisionPolicy.

ValidationDecisionPolicy interprets validation results
in the context of the chemical operation being attempted.

This is different from performing validation itself.

Validators identify problems with chemical information.

ValidationDecisionPolicy determines how validation
results should affect a requested operation.

StructureGenerationService depends on this abstraction.

The registration allows the service to receive
ValidationDecisionPolicy through constructor injection.

The policy is registered with a Scoped lifetime.
*/
builder.Services.AddScoped<IValidationDecisionPolicy, ValidationDecisionPolicy>();

/*
Register ChemicalIdentifierNormalizer as the implementation
of IChemicalIdentifierNormalizer.

ChemicalIdentifierNormalizer performs conservative
normalization of chemical identifier values.

For example, it removes surrounding whitespace
and applies uppercase normalization to InChIKey values.

ChemicalEntityResolver depends on the normalizer
when preparing identifiers for repository searches.

The registration allows the resolver to request
IChemicalIdentifierNormalizer rather than constructing
ChemicalIdentifierNormalizer directly.

The normalizer uses the Scoped lifetime.
*/
builder.Services.AddScoped<IChemicalIdentifierNormalizer, ChemicalIdentifierNormalizer>();

/*
Register DatabaseChemicalEntityRepository as the implementation
of IChemicalEntityRepository.

IChemicalEntityRepository defines the abstraction
used to retrieve chemical entities from a repository.

DatabaseChemicalEntityRepository provides the current
concrete implementation of that repository contract.

Registering the implementation through its interface
keeps the resolution and application layers independent
of the repository's infrastructure details.

The repository uses the Scoped lifetime.

Any dependencies required by the concrete repository
must also be available to the dependency-injection container.
*/
builder.Services.AddSingleton<IReadOnlyCollection<ExternalChemicalEntityDto>>(_ =>
{
    var path = builder.Configuration["ChemicalCatalog:Path"];
    if (!builder.Configuration.GetValue("ChemicalCatalog:Enabled", true))
    {
        return Array.Empty<ExternalChemicalEntityDto>();
    }
    path = string.IsNullOrWhiteSpace(path) ? Path.Combine(AppContext.BaseDirectory, "Catalog", "chebi.json") : Path.GetFullPath(path, builder.Environment.ContentRootPath);

    using var input = File.OpenRead(path);
    var options = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web);
    options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    var records = System.Text.Json.JsonSerializer.Deserialize<ExternalChemicalEntityDto[]>(input, options) ?? throw new InvalidDataException("The chemical catalog must contain a JSON array.");
    if (records.Any(record => record is null || string.IsNullOrWhiteSpace(record.ExternalId) || string.IsNullOrWhiteSpace(record.Name) || string.IsNullOrWhiteSpace(record.FormulaText)) || records.Select(record => record.ExternalId).Distinct(StringComparer.OrdinalIgnoreCase).Count() != records.Length)
    {
        throw new InvalidDataException("Chemical catalog records require unique IDs, names, and formulas.");
    }

    return records;
});
builder.Services.AddSingleton<IChemicalEntityMapper, ChemicalEntityMapper>();
builder.Services.AddSingleton<IChemicalEntityRepository, DatabaseChemicalEntityRepository>();

/*
Register ChemicalEntityResolver as the implementation
of IChemicalEntityResolver.

ChemicalEntityResolver coordinates chemical-entity
resolution using chemical identifiers.

It depends on IChemicalIdentifierNormalizer
and IChemicalEntityRepository.

The normalizer prepares identifiers for searching.

The repository provides access to stored chemical entities.

Because both dependencies have been registered,
the container has mappings for the interfaces
required by the resolver.

The resolver is registered with a Scoped lifetime.
*/
builder.Services.AddScoped<IChemicalEntityResolver, ChemicalEntityResolver>();

/*
Register OrganicClassificationRule as an implementation
of IChemicalClassificationRule.

OrganicClassificationRule examines ChemicalEntity
information and determines whether it should
contribute ChemicalCategory.Organic.

The current rule uses the presence of carbon
in a Molecule's MolecularGraph as its
first-stage organic-classification condition.

The registration associates the shared classification
interface with OrganicClassificationRule.

Multiple implementations of IChemicalClassificationRule
can be registered in the same service collection.

The rule uses the Scoped lifetime.
*/
builder.Services.AddScoped<IChemicalClassificationRule, OrganicClassificationRule>();
builder.Services.AddScoped<IChemicalClassificationRule, StructuralCategoryRule>();

/*
Register InorganicClassificationRule as another implementation
of IChemicalClassificationRule.

InorganicClassificationRule determines whether
a ChemicalEntity should contribute
ChemicalCategory.Inorganic.

The current implementation recognizes selected
inorganic entity types directly.

It also recognizes carbon-free Molecule objects
under the current first-stage classification policy.

This registration does not replace the previously
registered OrganicClassificationRule.

ASP.NET Core preserves multiple registrations
of the same interface.

When a component requests
IEnumerable<IChemicalClassificationRule>,
the container can supply both registered rules.

The rule uses the Scoped lifetime.
*/
builder.Services.AddScoped<IChemicalClassificationRule, InorganicClassificationRule>();

/*
Register the collection of chemical classification rules.

ChemicalEntityClassifier expects an IReadOnlyCollection of rules.

ASP.NET Core automatically resolves IEnumerable<T>, but it does
not automatically resolve IReadOnlyCollection<T>.

This factory obtains all registered classification rules and
converts them into the collection type expected by the classifier.
*/

builder.Services.AddScoped<IReadOnlyCollection<IChemicalClassificationRule>>(serviceProvider =>
{
    IEnumerable<IChemicalClassificationRule> rules = serviceProvider.GetRequiredService<IEnumerable<IChemicalClassificationRule>>();

    return rules.ToArray();
});

/*
Register EntityApplicabilityPolicy as the implementation
of IEntityApplicabilityPolicy.

EntityApplicabilityPolicy determines which
ChemicalOperation values are applicable
after the entity's categories have been established.

For example, the current policy enables Lewis
and condensed structure generation for Molecule entities.

It also enables skeletal structure generation
when the Molecule has the Organic category.

This responsibility is separate from determining
whether the entity is Organic or Inorganic.

The registration allows ChemicalEntityClassifier
to receive the applicability policy
through constructor injection.

The policy uses the Scoped lifetime.
*/
builder.Services.AddScoped<IEntityApplicabilityPolicy, EntityApplicabilityPolicy>();

/*
Register ChemicalEntityClassifier as the implementation
of IChemicalEntityClassifier.

ChemicalEntityClassifier coordinates the evaluation
of chemical classification rules.

It receives the registered classification rules
and IEntityApplicabilityPolicy.

The classification rules contribute
ChemicalCategory values.

The applicability policy determines which
ChemicalOperation values are appropriate
for the classified entity.

The classifier combines these contributions
into the classification result required
by the application.

The registration allows application services
to depend on IChemicalEntityClassifier
rather than constructing the classifier directly.

The classifier uses the Scoped lifetime.
*/
builder.Services.AddScoped<IChemicalEntityClassifier, ChemicalEntityClassifier>();

/*
Register MolecularFormulaGenerator as the implementation
of IMolecularFormulaGenerator.

IMolecularFormulaGenerator defines the contract
used to generate molecular formulas.

MolecularFormulaGenerator provides the concrete
formula-generation implementation.

The registration allows application components
to request the interface without constructing
the generator directly.

The generator uses the Scoped lifetime.
*/
builder.Services.AddSingleton<IMolecularFormulaGenerator, MolecularFormulaGenerator>();

/*
Register MolarMassCalculator as the implementation
of IMolarMassCalculator.

IMolarMassCalculator defines the contract
used to calculate molar mass.

MolarMassCalculator provides the concrete
calculation implementation.

The registration allows application components
to receive the calculator through
constructor injection.

The calculator uses the Scoped lifetime.
*/
builder.Services.AddScoped<IMolarMassCalculator, MolarMassCalculator>();

/*
Register PercentCompositionCalculator as the implementation
of IPercentCompositionCalculator.

IPercentCompositionCalculator defines the contract
used to calculate percentage composition.

PercentCompositionCalculator provides
the concrete calculation implementation.

The registration allows application services
to depend on the calculation interface
rather than constructing the implementation.

The calculator uses the Scoped lifetime.
*/
builder.Services.AddScoped<IPercentCompositionCalculator, PercentCompositionCalculator>();

/*
Register LewisStructureGenerator as the implementation
of ILewisStructureGenerator.

ILewisStructureGenerator defines the contract
used to generate Lewis-structure information.

LewisStructureGenerator provides the concrete
implementation of that operation.

The generator receives molecular structural information
and produces a LewisStructureModel.

The registration allows StructureGenerationService
to receive the generator through its interface.

The generator uses the Scoped lifetime.
*/
builder.Services.AddScoped<ILewisStructureGenerator, LewisStructureGenerator>();

/*
Register CondensedStructureGenerator as the implementation
of ICondensedStructureGenerator.

ICondensedStructureGenerator defines the contract
used to generate condensed structural representations.

CondensedStructureGenerator provides the concrete
implementation of that operation.

The current generator receives a MolecularGraph
and produces a TextStructureRepresentation.

The registration allows StructureGenerationService
to receive the generator through constructor injection.

The generator uses the Scoped lifetime.
*/
builder.Services.AddScoped<ICondensedStructureGenerator, CondensedStructureGenerator>();

/*
Register SkeletalStructureGenerator as the implementation
of ISkeletalStructureGenerator.

ISkeletalStructureGenerator defines the contract
used to generate skeletal structural representations.

SkeletalStructureGenerator coordinates molecular
two-dimensional layout and SVG rendering.

Its implementation depends on
IMolecular2DLayoutEngine and ISkeletalSvgRenderer.

Those dependencies must have concrete registrations
before the container can successfully construct
SkeletalStructureGenerator.

The current composition root does not invent
implementations for those dependencies.

The generator is registered with a Scoped lifetime.
*/
builder.Services.AddScoped<IMolecular2DLayoutEngine, Molecular2DLayoutEngine>();
builder.Services.AddScoped<ISkeletalSvgRenderer, SkeletalSvgRenderer>();
builder.Services.AddScoped<ISkeletalStructureGenerator, SkeletalStructureGenerator>();

/*
Register StructureGenerationService as a concrete service.

StructureGenerationService coordinates the molecular
structure-generation workflow.

Its responsibilities include invoking the Lewis,
condensed, and skeletal structure generators,
performing molecular-graph validation,
and interpreting validation decisions.

The service depends on interfaces representing
these individual responsibilities.

The dependency-injection container uses
the registered implementations when constructing
StructureGenerationService.

This registration exposes the concrete service type
rather than associating it with a separate interface.

The service uses the Scoped lifetime.

Successful construction still requires every
transitive dependency to have a valid implementation.
*/
builder.Services.AddScoped<StructureGenerationService>();

/*
Register CacheFreshnessPolicy as the implementation
of ICacheFreshnessPolicy.

ICacheFreshnessPolicy defines the contract
used to determine whether a cached property entry
should still be considered fresh.

CacheFreshnessPolicy compares a supplied timestamp
with the CachedPropertyEntry expiration timestamp.

The policy does not store mutable state
or independently access the system clock.

Because the policy is stateless, a shared
Singleton instance is suitable.

AddSingleton registers the implementation
for use throughout the application's lifetime.
*/
builder.Services.AddSingleton<ICacheFreshnessPolicy, CacheFreshnessPolicy>();

/*
Register MemoryChemicalPropertyCache as the implementation
of IChemicalPropertyCache.

IChemicalPropertyCache defines the operations
used to store and retrieve cached chemical-property entries.

MemoryChemicalPropertyCache provides the current
in-memory implementation of that contract.

The cache is registered as a Singleton.

This allows cached entries to remain available
across individual HTTP request scopes
while the application process remains running.

A Scoped cache would ordinarily create separate
cache instances for different request scopes.

Using Singleton allows the cache to maintain
shared application-level cached information.

The cache implementation must safely handle
concurrent access from multiple requests.

The current registration does not require
a separate database technology for cache storage.
*/
builder.Services.AddSingleton<IChemicalPropertyCache, MemoryChemicalPropertyCache>();


builder.Services.AddScoped<IChemicalPropertyProvider, OfflineChemicalPropertyProvider>();

builder.Services.AddScoped<CachedChemicalPropertyService>(serviceProvider =>
{ 
    return new CachedChemicalPropertyService(serviceProvider.GetRequiredService<IChemicalPropertyCache>(), serviceProvider.GetRequiredService<ICacheFreshnessPolicy>(), serviceProvider.GetRequiredService<IChemicalPropertyProvider>(), "offline", TimeSpan.FromHours(24));
});


/*
Register AnalyzeChemicalUseCase as the implementation
of IAnalyzeChemicalUseCase.

AnalyzeChemicalUseCase coordinates the application's
chemical-analysis workflow.

It depends on interfaces representing formula validation,
entity resolution, entity validation, classification,
formula generation, molar-mass calculation,
and percentage-composition calculation.

The use case receives these dependencies
through constructor injection.

Registering the use case through its interface
allows the web layer to request
IAnalyzeChemicalUseCase without constructing
the underlying services manually.

The use case uses the Scoped lifetime.
*/
builder.Services.AddScoped<IAnalyzeChemicalUseCase, AnalyzeChemicalUseCase>();

/*
Register SelectChemicalCandidateUseCase as the implementation
of ISelectChemicalCandidateUseCase.

This use case represents the application workflow
used to select a chemical candidate.

The interface separates the selection operation
from the concrete application implementation.

The web layer can therefore request
ISelectChemicalCandidateUseCase through
the dependency-injection container.

The container constructs the concrete use case
using its registered dependencies.

The use case uses the Scoped lifetime.
*/
builder.Services.AddScoped<ISelectChemicalCandidateUseCase, SelectChemicalCandidateUseCase>();

/*
Register the optical chemical structure recognition provider.

The Application layer depends on IOCSRProvider.

OCSRProviderAdapter provides the Infrastructure implementation.

The adapter currently throws NotSupportedException when recognition
is requested because no external OCSR provider has been integrated.
*/
builder.Services.AddScoped<IOCSRProvider>(services =>
{
    return new OCSRProviderAdapter(services.GetRequiredService<IChemicalEntityMapper>(), builder.Configuration["StructureRecognition:Python"] ?? "python3", Path.Combine(AppContext.BaseDirectory, "Recognition", "recognize_structure.py"), builder.Configuration["StructureRecognition:Osra"] ?? "osra");
});
builder.Services.AddSingleton<CompoundHandbook.Web.ViewModels.StructureReviewStore>();

/*
Register RecognizeStructureUseCase as the implementation
of IRecognizeStructureUseCase.

This use case represents the application workflow
used to recognize chemical structures
from supplied structure-image information.

The interface allows the web layer to depend
on the recognition workflow contract.

The concrete use case may depend on
additional recognition infrastructure.

Those dependencies must be registered
before the workflow can be constructed successfully.

The current composition root does not invent
an external optical chemical structure
recognition provider.

The use case uses the Scoped lifetime.
*/
builder.Services.AddScoped<IRecognizeStructureUseCase, RecognizeStructureUseCase>();

/*
Build the ASP.NET Core web application.

builder.Build() creates a WebApplication
using the configuration and service registrations
collected by WebApplicationBuilder.

The resulting WebApplication provides the methods
used to configure the HTTP request pipeline,
map endpoints, and start the web host.

The application object is stored in the
local variable named app.

Building the application does not necessarily
construct every registered service immediately.

Some missing dependencies may therefore remain
undetected until service validation or resolution.
*/
WebApplication app = builder.Build();

/*
Determine whether the application is running
outside the Development environment.

app.Environment provides information about
the current ASP.NET Core hosting environment.

IsDevelopment() returns true when the environment
is configured as Development.

The ! operator reverses the Boolean result.

Therefore, this block executes when the application
is not running in the Development environment.

Production-like environments should avoid exposing
detailed internal exception information directly
to users.

The middleware configured inside this block
provides conventional exception handling
and HTTP Strict Transport Security.
*/
if (!app.Environment.IsDevelopment())
{
    /*
    Configure the exception-handling middleware.

    UseExceptionHandler("/Error") configures
    the application to handle unhandled exceptions
    through the specified error-handling route.

    This helps prevent detailed internal exception
    information from being exposed directly
    in production responses.

    The "/Error" path identifies the route
    used by the exception handler.

    The application must provide a suitable
    error-handling endpoint for that route.
    */
    app.UseExceptionHandler("/Error");

    /*
    Enable HTTP Strict Transport Security.

    HTTP Strict Transport Security, commonly
    abbreviated HSTS, is a web security mechanism
    that instructs compatible browsers to use
    HTTPS for future requests to a host.

    UseHsts() adds the corresponding middleware
    using the application's configured HSTS options.

    This middleware is enabled only outside
    the Development environment.

    The current implementation uses the default
    ASP.NET Core HSTS configuration.
    */
    app.UseHsts();
}

/*
Enable HTTPS redirection middleware.

UseHttpsRedirection() redirects eligible
HTTP requests to HTTPS when an appropriate
HTTPS endpoint can be determined.

HTTPS encrypts communication between
the browser and the web server using TLS.

This helps protect information transmitted
between the user and the application.

The middleware is registered before
static-file serving and endpoint routing.

Its behavior depends on the application's
HTTPS configuration.
*/
app.UseHttpsRedirection();

/*
Enable static-file serving.

UseStaticFiles() allows ASP.NET Core
to serve supported static resources
from the configured web root.

Static resources may include CSS files,
JavaScript files, images, and other
web-interface assets.

The conventional ASP.NET Core web-root
directory is named wwwroot.

For example, the Compound Handbook
may use wwwroot/css/site.css
for its web-interface styling.

The current development plan introduces
the web-interface resources during Day 39.

This middleware prepares the application
to serve those resources.
*/
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; img-src 'self' data:; object-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'self'";

    // Reject oversized multipart requests before antiforgery reads the form body.
    if (HttpMethods.IsPost(context.Request.Method) && context.Request.Path.StartsWithSegments("/CompoundHandbook") && context.Request.ContentLength > OCSRProviderAdapter.MaximumUploadBytes + 65536)
    {
        context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
        await context.Response.WriteAsync("Upload a PNG or JPEG image up to 2 MB.");
        return;
    }

    await next(context);
});
app.UseStaticFiles();

/*
Enable endpoint routing middleware.

UseRouting() examines incoming HTTP requests
and matches their URLs against registered
application endpoints.

Routing allows the application to determine
which Razor Page or other endpoint should
handle a particular request.

The routing middleware makes endpoint
information available to later middleware
in the request-processing pipeline.

This is important for components such
as authorization middleware.

The current application maps Razor Pages
after configuring the middleware pipeline.
*/
app.UseRouting();

/*
Enable authorization middleware.

UseAuthorization() adds middleware that
evaluates authorization requirements
associated with selected endpoints.

Authorization determines whether a user
is permitted to access a particular resource
or perform a particular operation.

This is different from authentication,
which establishes the user's identity.

The Compound Handbook does not currently
define a custom authentication system.

However, registering authorization middleware
preserves the conventional ASP.NET Core
Razor Pages request pipeline.

Authorization policies and authentication
services can be introduced later when
the application requires them.

This call alone does not implement
a complete authentication system.
*/
app.UseAuthorization();

/*
Map Razor Pages into the application's
endpoint routing system.

MapRazorPages() registers the endpoints
associated with Razor Pages discovered
by the ASP.NET Core application.

This allows incoming requests to be routed
to the appropriate page handlers.

The Compound Handbook web interface
is planned for Day 39.

Once the corresponding Razor Pages exist,
their routes can be handled by the application.

The Razor Pages services were registered
earlier through AddRazorPages().
*/
app.MapRazorPages();

/*
Start the ASP.NET Core web application.

Run() starts the web host and begins
processing incoming HTTP requests.

The application uses the services,
middleware, and endpoints configured
earlier in Program.cs.

The method normally remains active
until the application is shut down.

This is the final executable startup
statement in the composition root.
*/
app.Run();

/*
Declare a public partial Program class.

The C# compiler generates a Program type
for an application using top-level statements.

The partial keyword allows the generated
Program type to be supplemented by
another declaration.

The public keyword makes Program accessible
to other assemblies.

This is useful for ASP.NET Core integration tests.

For example, WebApplicationFactory<Program>
can use the Program type to create a test host
for the Compound Handbook web application.

The current development plan introduces
WebApplicationSmokeTests.cs during Day 38.

That test class can use the public Program type
when constructing the integration-test host.

The class contains no fields, methods,
or application-specific behavior.

Its purpose is to expose the application's
entry-point type to the testing infrastructure.
*/
public partial class Program
{
    
}