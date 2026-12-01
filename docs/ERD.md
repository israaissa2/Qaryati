# Database Design

## Logical ERD

```mermaid
erDiagram
    GOVERNORATES ||--o{ VILLAGES : contains
    SOURCES o|--o{ VILLAGES : documents_origin
    VILLAGES ||--o{ VILLAGE_NAMES : has
    VILLAGES ||--o{ POPULATION_RECORDS : has
    VILLAGES ||--o{ KNOWLEDGE_ENTRIES : has
    VILLAGES ||--o{ NEARBY_PLACES : has
    VILLAGES o|--o{ NEARBY_PLACES : references
    SOURCES o|--o{ VILLAGE_NAMES : documents
    SOURCES ||--o{ POPULATION_RECORDS : documents
    SOURCES o|--o{ KNOWLEDGE_ENTRIES : documents
    SOURCES o|--o{ NEARBY_PLACES : documents

    GOVERNORATES {
        uuid Id PK
        string NameAr
        string NameEn
    }

    VILLAGES {
        uuid Id PK
        uuid GovernorateId FK
        uuid NameOriginSourceId FK
        string NameAr
        string NameEn
        string NameOrigin
        string Municipality
        decimal Latitude
        decimal Longitude
        string LocationDescription
        decimal ElevationMeters
        decimal LandAreaKm2
    }

    SOURCES {
        uuid Id PK
        string Title
        string Publisher
        string Url
        date PublishedDate
        string ReferenceDetails
    }

    VILLAGE_NAMES {
        uuid Id PK
        uuid VillageId FK
        uuid SourceId FK
        string Name
        int Kind
        string Language
    }

    POPULATION_RECORDS {
        uuid Id PK
        uuid VillageId FK
        uuid SourceId FK
        int Year
        bigint Population
        string Notes
    }

    KNOWLEDGE_ENTRIES {
        uuid Id PK
        uuid VillageId FK
        uuid SourceId FK
        int Kind
        string Title
        string Description
        string Category
        int EventYear
        decimal Latitude
        decimal Longitude
    }

    NEARBY_PLACES {
        uuid Id PK
        uuid VillageId FK
        uuid RelatedVillageId FK
        uuid SourceId FK
        string PlaceName
        int Kind
        string Relationship
        decimal DistanceKm
    }

    AUDIT_ENTRIES {
        uuid Id PK
        string ActorId
        datetime At
        string EntityType
        uuid EntityId
        string Action
        string BeforeJson
        string AfterJson
    }
```

Common version and review metadata are omitted from the
diagram for readability.

## Modeling Decisions

- Population observations are unique by village, year and source.
- Conflicting observations from different sources are preserved.
- Village records support Draft, Verified and Rejected states.
- Version tokens support optimistic concurrency.
- Foreign keys protect referenced resources.
- Knowledge kinds group historical, cultural and economic data.
- Audit history preserves actor, timestamp and change snapshots.
- ASP.NET Core Identity maintains users, roles and password hashes.

## Data Access

EF Core manages relational mapping, CRUD and transactions.

Dapper uses parameterized SQL for filtering, sorting,
counting and pagination.

Indexes support common village searches, record relationships,
population uniqueness and audit history lookups.

The EF Core migrations are the authoritative physical schema.
