# AI-Driven RMIS Model

## 1. Visual Architecture

```mermaid
flowchart LR
    A[Unstructured Inputs<br/>Email, PDF, Scan, Image, Handwritten Form] --> B[Ingestion Layer]
    B --> C[AI Extraction and Normalization<br/>OCR, LLM parsing, validation, classification]
    C --> D[Core RMIS Data Layer]
    D --> E[Risk Intelligence Layer]
    D --> F[Workflow and Case Management]
    D --> G[Analytics and Reporting]
    E --> F
    F --> G
    H[Users<br/>Risk Manager, Claims Adjuster, Safety, Leadership] --> I[Web App and Mobile App]
    I --> F
    I --> G
    I --> J[Conversational AI Assistant]
    J --> D
    J --> E
    K[External Systems<br/>TPA, Carrier, Policy, HR, Finance, Email, EDI] --> B
    K --> D
    G --> L[Dashboards, Reports, Alerts]

    subgraph Ingestion
        B
        C
    end

    subgraph Platform
        D
        E
        F
        G
    end

    subgraph Experience
        I
        J
        L
    end
```

## 2. Major Layers

### Data Ingestion Layer
- Accepts claims, incidents, policy records, emails, PDFs, and scanned documents.
- Connects with carriers, TPAs, HR, finance, and external reporting feeds.
- Must support client-specific ingestion channels, including FTP/SFTP folder monitoring, API feeds, email inboxes, portal uploads, and shared file drops.
- For FTP/SFTP-based ingestion, the platform should monitor tenant/client `incoming` folders, ingest eligible files, and move successfully processed files into a `processed` folder.
- Failed or invalid files should be routed to a client-specific exception location such as `error` or `rejected` for review.
- Must validate inbound structured files against predefined template schemas and determine whether the input schema matches an approved client or system template before normalization.
- Must support dry-run validation of inbound data against tenant-specific staging table schemas so import errors can be identified before any records are inserted.
- Must provide AI-assisted suggestions for mapping inbound file columns to the target tenant-specific staging table columns.

### AI Extraction and Normalization Layer
- Extracts fields from unstructured documents.
- Maps incoming content into structured RMIS entities.
- Detects missing values, duplicates, and confidence issues.

### Core RMIS Data Layer
- Stores claims, policies, incidents, exposures, payments, reserves, users, tasks, and documents.
- Acts as the source of truth for downstream workflows and analytics.
- Must support tenant-level metadata so each tenant can rename field labels and define tenant-specific custom fields without changing the global schema experience.
- Must be able to display reserve amounts based on available claim, incident, policy, financial, and user-provided inputs.

### Risk Intelligence Layer
- Calculates severity, fraud, compliance, and operational risk scores.
- Runs anomaly detection, root-cause insights, and recommended next actions.

### Workflow and Case Management Layer
- Routes work to adjusters, investigators, supervisors, and risk managers.
- Handles approvals, escalations, alerts, SLAs, and closures.

### Analytics and Reporting Layer
- Supports dashboards, scheduled reports, ad-hoc analysis, and portfolio monitoring.
- Exposes executive KPIs such as loss trends, incident rates, reserve movement, and turnaround time.
- Must be able to generate risk management dashboards, charts, tables, risk reports, OSHA reports, and other regulatory reports from available system data.

### User Experience Layer
- Provides web, mobile, and conversational access.
- Allows natural-language queries such as claim lookup, report generation, and status tracking.

## 3. Database / Entity Model

```mermaid
erDiagram
    ORGANIZATION ||--o{ LOCATION : has
    ORGANIZATION ||--o{ USER : employs
    ORGANIZATION ||--o{ POLICY : owns
    ORGANIZATION ||--o{ CLAIM : reports
    ORGANIZATION ||--o{ INCIDENT : records
    ORGANIZATION ||--o{ TENANT_FIELD_CONFIG : configures
    ORGANIZATION ||--o{ TENANT_CUSTOM_FIELD : defines

    LOCATION ||--o{ CLAIM : occurs_at
    LOCATION ||--o{ INCIDENT : occurs_at

    POLICY ||--o{ COVERAGE : includes
    POLICY ||--o{ EXPOSURE : covers
    POLICY ||--o{ CLAIM : may_cover

    INCIDENT ||--o| CLAIM : may_become
    CLAIM ||--o{ CLAIM_DOCUMENT : has
    CLAIM ||--o{ PAYMENT : has
    CLAIM ||--o{ RESERVE : has
    CLAIM ||--o{ NOTE : has
    CLAIM ||--o{ TASK : has
    CLAIM ||--o{ RISK_SCORE : has
    CLAIM ||--o{ WORKFLOW_EVENT : triggers
    CLAIM ||--o{ CUSTOM_FIELD_VALUE : has

    INCIDENT ||--o{ INCIDENT_DOCUMENT : has
    INCIDENT ||--o{ RISK_SCORE : has
    INCIDENT ||--o{ TASK : has
    INCIDENT ||--o{ CUSTOM_FIELD_VALUE : has

    POLICY ||--o{ CUSTOM_FIELD_VALUE : has
    EXPOSURE ||--o{ CUSTOM_FIELD_VALUE : has

    USER ||--o{ TASK : assigned_to
    USER ||--o{ NOTE : writes
    USER ||--o{ WORKFLOW_EVENT : performs

    DOCUMENT ||--o{ EXTRACTION_RESULT : produces
    EXTRACTION_RESULT ||--o{ EXTRACTED_FIELD : contains
    DOCUMENT ||--o{ AI_REVIEW : analyzed_by
    CLAIM ||--o{ AI_REVIEW : receives
    INCIDENT ||--o{ AI_REVIEW : receives

    ORGANIZATION {
        string organization_id PK
        string name
        string industry
        string hierarchy_path
    }

    LOCATION {
        string location_id PK
        string organization_id FK
        string name
        string address
    }

    USER {
        string user_id PK
        string organization_id FK
        string role
        string name
        string email
    }

    POLICY {
        string policy_id PK
        string organization_id FK
        string policy_number
        string carrier_name
        date effective_date
        date expiration_date
    }

    COVERAGE {
        string coverage_id PK
        string policy_id FK
        string coverage_type
        decimal limit_amount
        decimal deductible_amount
    }

    EXPOSURE {
        string exposure_id PK
        string policy_id FK
        string exposure_type
        decimal exposure_value
    }

    INCIDENT {
        string incident_id PK
        string organization_id FK
        string location_id FK
        date incident_date
        string incident_type
        string status
    }

    CLAIM {
        string claim_id PK
        string organization_id FK
        string location_id FK
        string policy_id FK
        string incident_id FK
        string claim_number
        string claim_type
        string status
    }

    DOCUMENT {
        string document_id PK
        string source_type
        string file_name
        string mime_type
        datetime uploaded_at
    }

    CLAIM_DOCUMENT {
        string claim_document_id PK
        string claim_id FK
        string document_id FK
    }

    INCIDENT_DOCUMENT {
        string incident_document_id PK
        string incident_id FK
        string document_id FK
    }

    EXTRACTION_RESULT {
        string extraction_result_id PK
        string document_id FK
        string model_name
        decimal confidence_score
        datetime extracted_at
    }

    EXTRACTED_FIELD {
        string extracted_field_id PK
        string extraction_result_id FK
        string field_name
        string field_value
        decimal confidence_score
    }

    TENANT_FIELD_CONFIG {
        string tenant_field_config_id PK
        string organization_id FK
        string entity_name
        string system_field_name
        string display_name
        boolean is_visible
        boolean is_required
    }

    TENANT_CUSTOM_FIELD {
        string tenant_custom_field_id PK
        string organization_id FK
        string entity_name
        string field_name
        string display_name
        string data_type
        boolean is_required
    }

    CUSTOM_FIELD_VALUE {
        string custom_field_value_id PK
        string tenant_custom_field_id FK
        string related_entity_type
        string related_entity_id
        string field_value
    }

    AI_REVIEW {
        string ai_review_id PK
        string document_id FK
        string review_type
        string summary
        string recommendation
        decimal confidence_score
    }

    RISK_SCORE {
        string risk_score_id PK
        string score_type
        string related_entity_type
        string related_entity_id
        decimal score_value
        string risk_band
    }

    PAYMENT {
        string payment_id PK
        string claim_id FK
        decimal amount
        date payment_date
        string payment_type
    }

    RESERVE {
        string reserve_id PK
        string claim_id FK
        decimal reserve_amount
        date reserve_date
        string reserve_type
    }

    NOTE {
        string note_id PK
        string claim_id FK
        string user_id FK
        datetime created_at
        string note_text
    }

    TASK {
        string task_id PK
        string assigned_user_id FK
        string related_entity_type
        string related_entity_id
        string task_type
        string status
        date due_date
    }

    WORKFLOW_EVENT {
        string workflow_event_id PK
        string claim_id FK
        string user_id FK
        string event_type
        datetime event_time
        string outcome
    }
```

## 4. Excel / CSV Template Structure

Use a flat working model for analysis and intake:

- `tenant_id`
- `record_id`
- `source_type`
- `intake_channel`
- `organization_name`
- `location_name`
- `policy_number`
- `claim_number`
- `incident_number`
- `claim_type`
- `incident_type`
- `loss_date`
- `reported_date`
- `status`
- `severity_score`
- `fraud_score`
- `compliance_score`
- `operational_risk_score`
- `overall_risk_score`
- `risk_band`
- `recommended_action`
- `assigned_to`
- `sla_due_date`
- `reserve_amount`
- `paid_amount`
- `document_count`
- `extraction_confidence`
- `ai_summary`
- `root_cause`
- `next_step`
- `closure_date`

## 5. Tenant Configuration Requirements

### Field Display Names Per Tenant
- Each tenant must be able to override the display label of standard fields.
- Example:
  - System field: `claim_number`
  - Tenant A display name: `Claim ID`
  - Tenant B display name: `Case Reference`

### Custom Fields Per Tenant
- Each tenant must be able to define custom fields for supported entities such as:
  - Claim
  - Incident
  - Policy
  - Exposure
- Custom field configuration should include:
  - `entity_name`
  - `field_name`
  - `display_name`
  - `data_type`
  - `is_required`
  - `default_value`
  - `validation_rule`
  - `is_searchable`

### Recommended Implementation Pattern
- Keep core system fields stable in the base schema.
- Store tenant label overrides in a tenant field configuration table or collection.
- Store tenant-defined custom field metadata separately from entity records.
- Store custom field values in a flexible structure keyed by tenant, entity type, and record id.
- Expose field configuration to the UI so forms, tables, exports, and reports render tenant-specific labels automatically.

## 6. Client-Specific Ingestion Requirements

### Multi-System Ingestion Per Client
- Each client or tenant may use a different combination of source systems.
- The platform must allow ingestion configuration per client, not only globally.
- Supported patterns should include:
  - FTP/SFTP monitored folders
  - Email inbox ingestion
  - API push or pull integrations
  - Web portal uploads
  - Shared network or managed file drop locations

### FTP/SFTP Monitoring Pattern
- Each client can be assigned one or more monitored FTP/SFTP locations.
- Typical folder structure:
  - `incoming`
  - `processed`
  - `error`
- Processing behavior:
  - Poll or watch the client `incoming` folder
  - Pick up newly arrived files
  - Run validation, extraction, and mapping
  - Move successfully processed files to `processed`
  - Move invalid or failed files to `error`
  - Persist file status, timestamps, and processing outcome in the audit trail

### Ingestion Metadata To Track
- `tenant_id`
- `source_system`
- `source_channel`
- `source_location`
- `source_file_name`
- `source_received_at`
- `processing_status`
- `processing_message`
- `processed_at`
- `archived_location`

### Recommended Implementation Pattern
- Store ingestion source configuration per tenant/client.
- Support mapping rules per source system because different clients may send different file layouts.
- Keep idempotency controls so files are not processed twice.
- Log file movement and processing status changes for traceability and support.

### Template Schema Validation
- The ingestion service must maintain predefined template schemas for supported file layouts.
- When a structured file is received, the platform must:
  - detect or select the expected template
  - validate column names, required fields, data types, and layout rules
  - determine whether the input file schema matches the predefined template schema
  - record match status, mismatches, and validation messages
- Possible outcomes:
  - exact match
  - compatible match with warnings
  - failed match
- Failed schema validation should stop downstream processing unless explicitly configured otherwise.

### Staging Schema Validation Without Import
- The platform must validate inbound data against staging table schemas before actual import.
- Validation must be able to run in a no-import or dry-run mode.
- Staging table schemas may differ by tenant, source system, or file type.
- The validation process should detect issues such as:
  - missing required columns
  - unexpected columns
  - invalid data types
  - field length violations
  - nullability violations
  - invalid code or reference values
  - duplicate keys within the file
  - duplicate keys against tenant-specific staging constraints when configured
- The system must return import-error results without inserting the file contents into staging or production tables.
- Validation results should be available to users and support teams before reprocessing.

### AI-Assisted Column Mapping
- The ingestion service must intelligently suggest mappings between inbound file columns and the selected staging table schema.
- Suggestions should consider:
  - column name similarity
  - synonyms and abbreviations
  - historical mappings for the same tenant or source system
  - data type compatibility
  - sample value patterns
  - template-schema context
- The platform should return, per inbound column:
  - suggested target column
  - confidence score
  - mapping rationale or explanation
  - ambiguity flag if multiple target columns are plausible
- Users should be able to review, accept, reject, or override suggested mappings before import.
- Accepted mappings should be reusable for future files from the same client, source system, or template.

### Template Metadata To Track
- `template_id`
- `template_name`
- `template_version`
- `schema_type`
- `expected_columns`
- `required_columns`
- `detected_columns`
- `schema_match_status`
- `schema_validation_message`
- `schema_validated_at`

### Staging Validation Metadata To Track
- `staging_schema_id`
- `staging_schema_name`
- `staging_schema_version`
- `staging_validation_mode`
- `staging_validation_status`
- `staging_error_count`
- `staging_warning_count`
- `staging_validation_report`
- `staging_validated_at`

### Mapping Metadata To Track
- `source_column_name`
- `suggested_target_column`
- `mapping_confidence_score`
- `mapping_status`
- `mapping_rationale`
- `mapping_approved_by`
- `mapping_approved_at`
- `mapping_rule_source`

## 7. Model Specific To This AI-Driven RMIS Project

### Core Problem
Traditional RMIS products depend on manual intake, fragmented workflows, and delayed reporting. Your model should center on converting unstructured claim intake into structured, risk-aware, workflow-ready records.

### Recommended AI-Driven Operating Model

#### A. Intelligent Intake
- Input: email, PDF, scan, image, handwritten form, portal submission, FTP/SFTP monitored file drops, API feeds.
- AI tasks: OCR, document classification, template-schema validation, staging-schema dry-run validation, AI-assisted column mapping, field extraction, entity matching, duplicate detection.
- Output: validated claim or incident record with confidence scores.

#### B. Claim and Incident Normalization
- Standardize claimant, policy, loss type, location, injury type, reserve fields, and attachments.
- Link documents to the correct claim, incident, and policy.
- Map extracted values into both standard fields and tenant-defined custom fields where configured.
- Respect client-specific source mappings so different inbound file structures can land in the same normalized RMIS model.
- Proceed to import only after template validation and tenant-specific staging validation pass or are explicitly overridden.
- Reuse approved mapping rules where possible and let AI suggest new mappings when new or changed file layouts appear.

#### C. Reserve Amount Display
- The model must be able to display reserve amounts based on inbound or derived financial inputs.
- Reserve display should support:
  - current reserve amount
  - reserve history
  - reserve type when applicable
  - reserve changes over time
- Reserve amounts may come from imported claim data, staging inputs, user updates, or downstream financial calculations.
- The displayed reserve amount should be available in claim views, reports, dashboards, and conversational responses where relevant.

#### D. Risk Scoring
- `Severity score`: predicted impact or cost.
- `Fraud score`: suspicious patterns, inconsistency, or anomaly likelihood.
- `Compliance score`: missing forms, deadlines, or regulatory reporting gaps.
- `Operational score`: processing delay, handoff risk, data quality issues.
- `Overall risk score`: weighted aggregate of the above.

Example:

```text
overall_risk_score =
0.35 * severity_score +
0.25 * fraud_score +
0.20 * compliance_score +
0.20 * operational_risk_score
```

#### E. Workflow Automation
- Low risk: auto-route to standard queue.
- Medium risk: assign adjuster and request missing documents.
- High risk: escalate to supervisor, SIU, legal, or compliance team.

#### F. Conversational RMIS
- Natural-language claim search.
- Status lookups.
- Report generation.
- Suggested next actions.
- Executive questions like:
  - "Show all open workers comp claims with high fraud scores."
  - "Generate a monthly loss trend report by location."

#### G. Reporting and Decision Support
- Real-time dashboards for claim volume, cycle time, reserve movement, fraud alerts, and incident hotspots.
- Scheduled outputs for operations, safety, finance, and leadership.
- Exports and reports must respect tenant display names and include tenant-specific custom fields when requested.
- The model must be able to generate:
  - operational dashboards
  - management dashboards
  - charts and visual analytics
  - tabular reports
  - ad-hoc risk reports
  - scheduled risk reports
  - OSHA reports
  - regulatory compliance reports
- Generated outputs should support filtering, grouping, drill-down, export, and tenant-specific display labels.
- Report generation should be available through the UI, scheduled jobs, APIs, and conversational AI requests where appropriate.

## 8. Recommended MVP

If you want to build this in phases, start with:

1. Unstructured document intake
2. Claim and incident entity creation
3. Severity and fraud scoring
4. Task routing and escalation
5. Dashboard and natural-language reporting

Early ingestion support should include at least one monitored FTP/SFTP source with `incoming` and `processed` handling.

## 9. Suggested Tech Mapping

- `Angular`: web UI and dashboards
- `.NET Core`: core RMIS APIs, business rules, workflow services
- `Python/FastAPI`: AI extraction, scoring, and orchestration services
- `LangGraph`: agentic workflows for review, validation, and recommendation
- `MongoDB`: document-heavy claim and intake storage
- `GitHub Actions`: CI/CD and automation
