# RMIS Module Requirements

## 1. Purpose

This document consolidates:

- RMIS module and feature requirements derived from [RMIS-features.csv](C:/inas-Code/semicolons2026/RMIS-features.csv)
- AI-driven RMIS requirements defined during solution modeling
- Multi-tenant, ingestion, validation, reserve, dashboard, reporting, and compliance requirements discussed for this project

The target system is a multi-tenant, AI-driven Risk Management Information System focused on claims ingestion, claims operations, risk visibility, and regulatory reporting.

## 2. Scope

The system must support:

- multi-tenant RMIS operations
- claims and incident intake from multiple channels
- policy, reserve, payment, and task management
- AI-assisted ingestion, validation, and mapping
- configurable tenant metadata and custom fields
- dashboards, risk reports, OSHA outputs, and regulatory reporting

## 3. Module List

The RMIS software is organized into the following modules:

1. Tenant Configuration and Metadata
2. Data Ingestion and Source Integration
3. Template, Mapping, and Staging Validation
4. Claims and Incident Management
5. Policy and Coverage Management
6. Reserve and Financial Management
7. Risk Intelligence and Scoring
8. Workflow and Task Management
9. Dashboards, Analytics, and Reporting
10. Environmental, Health, and Safety
11. Additional Risk Modules
12. Conversational AI and User Experience
13. Security, Audit, and Operational Controls

## 4. Cross-Cutting Requirements

### 4.1 Multi-Tenant Requirements

- The system shall support multiple tenants in a shared RMIS platform.
- Each tenant shall have isolated configuration, source mappings, metadata, and business data access controls.
- The system shall store data for different tenants in separate tables and separate schemas.
- The system shall support a dedicated test-tenant for simulation and non-production end-to-end validation.
- Each tenant shall be able to define custom display names for standard entity fields.
- Each tenant shall be able to define tenant-specific custom fields for supported entities.
- Tenant-specific labels and custom fields shall be reflected in forms, tables, dashboards, reports, APIs, and exports.

### 4.2 AI Requirements

- The system shall use AI to assist with document classification, extraction, normalization, field matching, and anomaly detection.
- The system shall provide AI-assisted column mapping suggestions from inbound file columns to tenant-specific staging table columns.
- AI mapping suggestions shall include confidence and a mapping explanation when available.
- Users shall be able to accept, reject, or override AI mapping suggestions.
- The system shall reuse approved mappings for future files from the same tenant, source system, or template when configured.

### 4.3 Reporting and Compliance Requirements

- The system shall generate dashboards, charts, tables, risk reports, OSHA reports, and other regulatory reports.
- Reports shall support filtering, grouping, sorting, drill-down, export, and scheduled delivery.
- The system shall support UI-driven, API-driven, scheduled, and conversational report generation.

## 5. Module Requirements

## 5.1 Tenant Configuration and Metadata

### Objective

Provide tenant-specific configuration for labels, custom fields, templates, staging schemas, and reusable mappings.

### Functional Requirements

- The system shall allow tenant administrators to rename standard fields per tenant.
- The system shall allow tenant administrators to define custom fields for claim, incident, policy, exposure, and other supported entities.
- The system shall support field metadata including display name, data type, required flag, searchability, default value, and validation rule.
- The system shall support tenant-specific ingestion configurations, template assignments, staging schema definitions, and mapping rule administration.
- The system shall support tenant-specific physical data isolation aligned to separate tables and separate schemas.
- The system shall support creation and maintenance of reusable test data sets for a test-tenant.
- The system shall support bulk import of users across supported personas and custom roles.
- The system shall version tenant configuration changes where applicable.

## 5.2 Data Ingestion and Source Integration

### Objective

Accept inbound data from multiple client-specific systems and channels.

### Functional Requirements

- The system shall support data ingestion from email, API, portal upload, shared file drops, and FTP/SFTP sources.
- The system shall support multiple ingestion source definitions per tenant.
- The system shall support client-specific source configuration rather than a single global source model.
- The system shall support sample data ingestion for all supported entities of a designated test client within a dedicated test-tenant.
- The system shall support test data ingestion into a test-tenant for simulation and regression purposes.
- The system shall provide a screen where users can select predefined data files for various entities and submit them programmatically for ingestion testing.
- The system shall provide supporting data entities and a configuration screen to define ingestion settings for test data files.
- The system shall support scheduled ingestion of predefined test data files at configured times.
- For FTP/SFTP ingestion, the system shall monitor tenant-specific `incoming` folders.
- Successfully processed input files shall be moved to tenant-specific `processed` folders.
- Failed or invalid files shall be moved to tenant-specific `error` or `rejected` locations.
- The system shall capture source metadata including source system, source location, source file name, source received time, and processing status.

## 5.3 Template, Mapping, and Staging Validation

### Objective

Validate inbound structured files and confirm they can be safely mapped and loaded.

### Functional Requirements

- The system shall maintain a registry of predefined template schemas.
- The system shall validate inbound structured files against approved template schemas.
- The system shall determine whether the input file is an exact match, compatible match with warnings, or failed match.
- The system shall record schema validation messages and mismatch details.
- The system shall support tenant-specific staging table schemas.
- The system shall validate inbound data against tenant-specific staging schemas before import.
- The system shall support dry-run or no-import validation mode.
- The system shall detect import issues including missing columns, invalid types, unexpected columns, field length violations, nullability violations, invalid code values, and duplicate key issues.
- The system shall return staging validation errors without inserting data into staging or production tables.
- The system shall provide AI-assisted mapping suggestions between inbound columns and staging table columns.
- Approved mappings shall be storable for reuse.

## 5.4 Claims and Incident Management

### Objective

Manage the lifecycle of claims and incidents from intake through closure.

### Functional Requirements

- The system shall create and manage claim records and incident records.
- The system shall link incidents to resulting claims when applicable.
- The system shall support claim intake through web intake portals and mobile-capable channels.
- The system shall store claim notes, documents, paperless files, and task associations.
- The system shall support general liability, property, auto, and workers compensation use cases.
- The system shall support root cause investigation and incident tracking where applicable.

### Included Baseline Features

- Web intake portal
- Multi-level hierarchy
- TPA outbound and inbound interface
- Carrier outbound and inbound interface
- Claim handling quality audit automation
- Return-to-work automation
- Predictive modeling
- Adjuster notes
- Paperless files
- ISO integration
- EDI reporting
- Email and calendar integration
- Incident intake including mobile app

## 5.5 Policy and Coverage Management

### Objective

Maintain policy structures, coverage relationships, and certificate information.

### Functional Requirements

- The system shall maintain policy listings and detailed policy records.
- The system shall support underwriting-related policy information.
- The system shall support certificate issuance and certificate tracking.
- The system shall support mono-line and multi-line policy attachment structures.
- The system shall support coverage gap and overlap analysis.
- The system shall support policy erosion tracking and deductible reimbursement tracking.
- The system shall support tenant-specific display labels for policy fields.

### Included Baseline Features

- Policy listing
- Policy details
- Underwriting
- Certificate issuance
- Certificate tracking
- Ability to attach mono-line and multi-line
- System generated policy tower maps
- Ability to model various policy terms
- Coverage gaps and overlaps
- Policy erosion
- Deductible reimbursement tracking

## 5.6 Reserve and Financial Management

### Objective

Store, calculate, and display reserve-related financial information.

### Functional Requirements

- The system shall store reserve records by claim.
- The system shall store reserve type and reserve change history.
- The system shall display reserve amount based on imported values, user updates, reserve transactions, or derived financial inputs.
- The system shall display current reserve amount, reserve history, and reserve movement where relevant.
- The system shall make reserve amount available in claim screens, dashboards, reports, and conversational responses.
- The system shall support financial functions such as payment submission, check writing, ACH, and related controls where configured.

### Included Baseline Features

- Reserve analysis
- Submit AP transactions for payment
- Check writing / ACH
- Positive pay

## 5.7 Risk Intelligence and Scoring

### Objective

Use analytics and AI to prioritize work and identify elevated risk.

### Functional Requirements

- The system shall generate severity, fraud, compliance, and operational risk scores.
- The system shall generate an overall risk score or risk band from component scores.
- The system shall support predictive modeling and anomaly detection.
- The system shall allow AI to suggest next steps or escalation actions.
- The system shall support risk scoring on imported or manually updated claim data.

### Included Baseline Features

- Predictive modeling
- Integrated business intelligence
- Integrated ad-hoc analytics
- Real-time analytics platform
- Ability for dashboards to alert users
- KPIs
- Loss forecasting
- Total Cost of Risk calculations

## 5.8 Workflow and Task Management

### Objective

Coordinate claim handling, review, approvals, and escalation.

### Functional Requirements

- The system shall create and route tasks to users or teams.
- The system shall support triggered workflows, configurable workflows, and approval processes.
- The system shall support user-configured approval flows where enabled.
- The system shall support email alerts, outbound messages, outbound reports, field updates, and record creation from workflows.
- The system shall support escalation to supervisor, SIU, legal, or compliance teams for high-risk claims.
- The system shall support SLA tracking and diary/calendar management.

### Included Baseline Features

- Triggered workflow available
- User configured workflow
- Graphical workflow designer
- Approval processes available
- User configured approval processes
- Graphical approval designer
- Inbound e-mail triggered workflow
- Task assignments
- Email alerts
- Outbound messages
- Outbound reports
- Approval process
- SMS text messages
- Field updates
- Add new records
- Launch Web-services
- Mail merge

## 5.9 Dashboards, Analytics, and Reporting

### Objective

Deliver operational and leadership visibility through dashboards, charts, tables, and reports.

### Functional Requirements

- The system shall generate operational dashboards and management dashboards.
- The system shall generate charts, visual analytics, tables, and tabular reports.
- The system shall generate ad-hoc risk reports and scheduled risk reports.
- The system shall support configurable report definitions and scheduled report generation.
- The system shall generate OSHA reports and other regulatory compliance reports.
- The system shall support report exports to formats such as PDF and Excel where configured.
- The system shall support searchable PDF reports where configured.
- The system shall support dashboard drill-down and custom data views.
- The system shall support tenant-specific labels and custom fields in dashboards and reports.

### Included Baseline Features

- Dashboards available
- Graphical dashboard builder
- Drill down capabilities
- Ability for users to create their own custom data views
- Geographic mapping widgets and GPS capabilities
- PowerPoint and Excel plugins
- Integrated report writer
- As of date reporting
- Automatic scheduling of reports
- Ability to schedule and burst report pages to recipients
- Searchable PDF reports
- Ability to download to Excel and PDF
- Standard OSHA reports and logs
- NCCI reporting
- Loss triangles

## 5.10 Environmental, Health, and Safety

### Objective

Support safety, incident prevention, and OSHA-related workflows.

### Functional Requirements

- The system shall support incident reporting and accident or illness investigation.
- The system shall support root cause analysis and safety observation reporting.
- The system shall support corrective action management.
- The system shall support tracking of training, certifications, SDS, and DART-related metrics.
- The system shall support OSHA-related reporting outputs from system data.

### Included Baseline Features

- Incident reporting
- Accident / Illness investigation
- Root cause analysis
- Safety observation reporting
- Anonymous web-based reporting
- Behavioral based safety observation
- SDS tracking
- Corrective actions management
- Track training and certifications
- COPE tracking
- DART rates and incident rates per exposure

## 5.11 Additional Risk Modules

### Objective

Provide optional modules beyond the core claims and policy scope.

### Functional Requirements

- The system shall support optional modules such as fleet, asset, contract, litigation, and bond tracking where enabled.
- The system shall support MMSEA-related workflows where enabled.
- The system shall allow additional modules to be enabled per tenant or client program.

### Included Baseline Features

- Fleet / vehicle management
- Asset management
- Contract management
- Litigation management
- Bonds
- MMSEA

## 5.12 Conversational AI and User Experience

### Objective

Provide natural-language access and modern end-user interaction patterns.

### Functional Requirements

- The system shall provide conversational claim search and status lookup.
- The system shall allow users to request reports and dashboards through natural-language prompts.
- The system shall allow conversational retrieval of reserve amounts and claim summaries.
- The system shall provide mobile-capable access for supported functions.
- The system shall support both role-based UI navigation and AI-assisted interaction.

## 5.13 Security, Audit, and Operational Controls

### Objective

Maintain auditability, control, and operational reliability across ingestion and RMIS operations.

### Functional Requirements

- The system shall keep an audit trail for source file receipt, file movement, schema validation, staging validation, mapping approval, claim updates, reserve changes, and report generation.
- The system shall support idempotency controls to reduce duplicate file processing.
- The system shall preserve validation results and import-error details for support and review.
- The system shall enforce tenant-aware access control for data and configuration.
- The system shall validate that tenant data cannot be read, written, or reported across separate tenant schemas except through explicitly authorized cross-tenant administrative functions.
- The system shall allow controlled simulation within a dedicated test-tenant using sample data so business flows can be demonstrated and validated without affecting production tenant data.

## 6. Non-Functional Requirements

- The system should scale to multiple tenants with different source formats and configurations.
- The system should support near-real-time dashboard refresh for operational views where feasible.
- The system should be maintainable through separate configuration for labels, templates, staging schemas, and mappings.
- The system should provide traceability from inbound file to final claim/report output.
- The system should support future expansion of AI-assisted workflows and additional modules.

## 7. Recommended MVP Scope

The recommended MVP should include:

1. Tenant configuration for field labels and custom fields
2. Source integration for at least email and FTP/SFTP
3. Template schema validation
4. AI-assisted column mapping
5. Dry-run staging validation
6. Claim and incident record creation
7. Reserve amount display
8. Severity and fraud scoring
9. Task routing and escalation
10. Dashboards, risk reports, and OSHA reporting
