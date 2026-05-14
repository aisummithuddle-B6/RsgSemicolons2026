# RMIS Implementation Roadmap

## Gantt-Style Phase Plan

| Phase | Name | Duration (Sprints) | Sprint Window | Depends On | Key Deliverables |
|---|---|---:|---|---|---|
| P1 | Platform Security and Tenant Isolation | 2 | S1-S2 | - | Security Audit and Operational Controls: Adjuster persona access; Security Audit and Operational Controls: Admin persona access; Security Audit and Operational Controls: Custom roles and permissions; Security Audit and Operational Controls: Employee-supervisor persona access |
| P2 | Tenant Metadata and User Administration | 2 | S3-S4 | P1 | Tenant Configuration and Metadata: Tenant-specific custom fields; Tenant Configuration and Metadata: Tenant-specific display names |
| P3 | Test Tenant and Test Data Simulation | 2 | S5-S6 | P1,P2 | Data Ingestion and Source Integration: Programmatic test data ingestion screen; Data Ingestion and Source Integration: Sample data ingestion for test-client entities; Data Ingestion and Source Integration: Scheduled test data ingestion; Data Ingestion and Source Integration: Test data ingestion |
| P4 | Ingestion Channel Foundation | 2 | S7-S8 | P1,P2,P3 | Data Ingestion and Source Integration: Client-specific ingestion setup; Data Ingestion and Source Integration: Error file routing; Data Ingestion and Source Integration: FTP incoming monitoring; Data Ingestion and Source Integration: Multi-source ingestion |
| P5 | Template Mapping and Validation | 2 | S9-S10 | P4 | Template Mapping and Staging Validation: AI-assisted column mapping; Template Mapping and Staging Validation: Dry-run staging validation; Template Mapping and Staging Validation: Mapping approval flow; Template Mapping and Staging Validation: Reusable mapping rules |
| P6 | Core Claims and Incident Operations | 3 | S11-S13 | P5 | Claims and Incident Management: Adjuster notes; Claims and Incident Management: Auto; Claims and Incident Management: Carrier outbound and inbound interface; Claims and Incident Management: Claim handling quality audit automation |
| P7 | Policy Reserve and Financial Operations | 2 | S14-S15 | P6 | Policy and Coverage Management: Ability to attach mono-line and multi-line; Policy and Coverage Management: Ability to model various policy terms; Policy and Coverage Management: Certificate issuance; Policy and Coverage Management: Certificate tracking |
| P8 | Workflow Task and Queue Operations | 2 | S16-S17 | P6,P7 | Workflow and Task Management: Add new records; Workflow and Task Management: Approval processes available; Workflow and Task Management: Email alerts; Workflow and Task Management: Escalation routing |
| P9 | EHS and Compliance Operations | 2 | S18-S19 | P6,P8 | Environmental Health and Safety: Accident or Illness investigation; Environmental Health and Safety: Anonymous web-based reporting; Environmental Health and Safety: Behavioral based safety observation; Environmental Health and Safety: COPE tracking |
| P10 | Dashboards Reports and Admin Analytics | 3 | S20-S22 | P6,P7,P8,P9 | Dashboards Analytics and Reporting: Ability to download to Excel and PDF; Dashboards Analytics and Reporting: Ability to schedule and burst report pages to recipients; Dashboards Analytics and Reporting: Admin dashboard for overall and tenant-wise reporting; Dashboards Analytics and Reporting: As of date reporting |
| P11 | Risk Intelligence and Advanced Analytics | 2 | S23-S24 | P6,P7,P8 | Risk Intelligence and Scoring: Anomaly detection; Risk Intelligence and Scoring: Compliance score; Risk Intelligence and Scoring: Fraud score; Risk Intelligence and Scoring: Operational risk score |
| P12 | Additional Risk Modules and Conversational Experience | 2 | S25-S26 | P6,P7,P8,P10,P11 | Additional Risk Modules: Asset management; Additional Risk Modules: Bonds; Additional Risk Modules: Contract management; Additional Risk Modules: Fleet or vehicle management |

## Timeline View

| Phase | S1 | S2 | S3 | S4 | S5 | S6 | S7 | S8 | S9 | S10 | S11 | S12 | S13 | S14 | S15 | S16 | S17 | S18 | S19 | S20 | S21 | S22 | S23 | S24 | S25 | S26 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| P1 Platform Security and Tenant Isolation | ?? | ?? |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| P2 Tenant Metadata and User Administration |  |  | ?? | ?? |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| P3 Test Tenant and Test Data Simulation |  |  |  |  | ?? | ?? |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| P4 Ingestion Channel Foundation |  |  |  |  |  |  | ?? | ?? |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| P5 Template Mapping and Validation |  |  |  |  |  |  |  |  | ?? | ?? |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| P6 Core Claims and Incident Operations |  |  |  |  |  |  |  |  |  |  | ?? | ?? | ?? |  |  |  |  |  |  |  |  |  |  |  |  |  |
| P7 Policy Reserve and Financial Operations |  |  |  |  |  |  |  |  |  |  |  |  |  | ?? | ?? |  |  |  |  |  |  |  |  |  |  |  |
| P8 Workflow Task and Queue Operations |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | ?? | ?? |  |  |  |  |  |  |  |  |  |
| P9 EHS and Compliance Operations |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | ?? | ?? |  |  |  |  |  |  |  |
| P10 Dashboards Reports and Admin Analytics |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | ?? | ?? | ?? |  |  |  |  |
| P11 Risk Intelligence and Advanced Analytics |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | ?? | ?? |  |  |
| P12 Additional Risk Modules and Conversational Experience |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | ?? | ?? |

## Phase Notes
### P1 Platform Security and Tenant Isolation
- Depends on: None
- Example included features:
  - Security Audit and Operational Controls: Adjuster persona access
  - Security Audit and Operational Controls: Admin persona access
  - Security Audit and Operational Controls: Custom roles and permissions
  - Security Audit and Operational Controls: Employee-supervisor persona access
  - Security Audit and Operational Controls: Operations-team persona access
  - Security Audit and Operational Controls: Persona-based data permissions
  - Security Audit and Operational Controls: Persona-based screen visibility
  - Security Audit and Operational Controls: Separate tenant data tables and schemas

### P2 Tenant Metadata and User Administration
- Depends on: P1
- Example included features:
  - Tenant Configuration and Metadata: Tenant-specific custom fields
  - Tenant Configuration and Metadata: Tenant-specific display names

### P3 Test Tenant and Test Data Simulation
- Depends on: P1,P2
- Example included features:
  - Data Ingestion and Source Integration: Programmatic test data ingestion screen
  - Data Ingestion and Source Integration: Sample data ingestion for test-client entities
  - Data Ingestion and Source Integration: Scheduled test data ingestion
  - Data Ingestion and Source Integration: Test data ingestion
  - Data Ingestion and Source Integration: Test data ingestion configuration screen and entities
  - Tenant Configuration and Metadata: Test data creation
  - Tenant Configuration and Metadata: Test-tenant simulation environment

### P4 Ingestion Channel Foundation
- Depends on: P1,P2,P3
- Example included features:
  - Data Ingestion and Source Integration: Client-specific ingestion setup
  - Data Ingestion and Source Integration: Error file routing
  - Data Ingestion and Source Integration: FTP incoming monitoring
  - Data Ingestion and Source Integration: Multi-source ingestion
  - Data Ingestion and Source Integration: Processed file movement
  - Security Audit and Operational Controls: Idempotent file processing
  - Security Audit and Operational Controls: Ingestion audit trail

### P5 Template Mapping and Validation
- Depends on: P4
- Example included features:
  - Template Mapping and Staging Validation: AI-assisted column mapping
  - Template Mapping and Staging Validation: Dry-run staging validation
  - Template Mapping and Staging Validation: Mapping approval flow
  - Template Mapping and Staging Validation: Reusable mapping rules
  - Template Mapping and Staging Validation: Schema match result
  - Template Mapping and Staging Validation: Template schema registry
  - Template Mapping and Staging Validation: Template schema validation
  - Template Mapping and Staging Validation: Tenant-specific staging schemas

### P6 Core Claims and Incident Operations
- Depends on: P5
- Example included features:
  - Claims and Incident Management: Adjuster notes
  - Claims and Incident Management: Auto
  - Claims and Incident Management: Carrier outbound and inbound interface
  - Claims and Incident Management: Claim handling quality audit automation
  - Claims and Incident Management: Claim record creation
  - Claims and Incident Management: EDI reporting
  - Claims and Incident Management: General Liability
  - Claims and Incident Management: ISO integration

### P7 Policy Reserve and Financial Operations
- Depends on: P6
- Example included features:
  - Policy and Coverage Management: Ability to attach mono-line and multi-line
  - Policy and Coverage Management: Ability to model various policy terms
  - Policy and Coverage Management: Certificate issuance
  - Policy and Coverage Management: Certificate tracking
  - Policy and Coverage Management: Coverage gaps and overlaps
  - Policy and Coverage Management: Deductible reimbursement tracking
  - Policy and Coverage Management: Policy details
  - Policy and Coverage Management: Policy erosion

### P8 Workflow Task and Queue Operations
- Depends on: P6,P7
- Example included features:
  - Workflow and Task Management: Add new records
  - Workflow and Task Management: Approval processes available
  - Workflow and Task Management: Email alerts
  - Workflow and Task Management: Escalation routing
  - Workflow and Task Management: Field updates
  - Workflow and Task Management: Graphical workflow designer
  - Workflow and Task Management: Inbound e-mail triggered workflow
  - Workflow and Task Management: Launch Web-services

### P9 EHS and Compliance Operations
- Depends on: P6,P8
- Example included features:
  - Environmental Health and Safety: Accident or Illness investigation
  - Environmental Health and Safety: Anonymous web-based reporting
  - Environmental Health and Safety: Behavioral based safety observation
  - Environmental Health and Safety: COPE tracking
  - Environmental Health and Safety: Corrective actions management
  - Environmental Health and Safety: DART rates and incident rates per exposure
  - Environmental Health and Safety: Incident reporting
  - Environmental Health and Safety: Root cause analysis

### P10 Dashboards Reports and Admin Analytics
- Depends on: P6,P7,P8,P9
- Example included features:
  - Dashboards Analytics and Reporting: Ability to download to Excel and PDF
  - Dashboards Analytics and Reporting: Ability to schedule and burst report pages to recipients
  - Dashboards Analytics and Reporting: Admin dashboard for overall and tenant-wise reporting
  - Dashboards Analytics and Reporting: As of date reporting
  - Dashboards Analytics and Reporting: Automatic scheduling of reports
  - Dashboards Analytics and Reporting: Custom data views
  - Dashboards Analytics and Reporting: Dashboard and report generation
  - Dashboards Analytics and Reporting: Dashboards available

### P11 Risk Intelligence and Advanced Analytics
- Depends on: P6,P7,P8
- Example included features:
  - Risk Intelligence and Scoring: Anomaly detection
  - Risk Intelligence and Scoring: Compliance score
  - Risk Intelligence and Scoring: Fraud score
  - Risk Intelligence and Scoring: Operational risk score
  - Risk Intelligence and Scoring: Overall risk score
  - Risk Intelligence and Scoring: Severity score

### P12 Additional Risk Modules and Conversational Experience
- Depends on: P6,P7,P8,P10,P11
- Example included features:
  - Additional Risk Modules: Asset management
  - Additional Risk Modules: Bonds
  - Additional Risk Modules: Contract management
  - Additional Risk Modules: Fleet or vehicle management
  - Additional Risk Modules: Litigation management
  - Additional Risk Modules: MMSEA
  - Conversational AI and User Experience: Conversational claim search
  - Conversational AI and User Experience: Conversational reporting
