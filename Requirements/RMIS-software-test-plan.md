# RMIS Software Test Plan

## 1. Document Purpose

This test plan defines the approach for validating the AI-driven, multi-tenant RMIS software system. It covers functional, integration, validation, security, workflow, reporting, and tenant-specific testing across the major modules of the platform.

This plan is aligned with:

- [RMIS-module-requirements.md](C:/inas-Code/semicolons2026/Requirements/RMIS-module-requirements.md)
- [RMIS-feature-requirements.csv](C:/inas-Code/semicolons2026/Requirements/RMIS-feature-requirements.csv)
- [RMIS-feature-test-cases.csv](C:/inas-Code/semicolons2026/Requirements/RMIS-feature-test-cases.csv)

## 2. Test Objectives

The objectives of testing are to confirm that:

- the RMIS platform satisfies module and feature requirements
- tenant-specific configuration behaves correctly
- ingestion, template validation, mapping, and dry-run staging validation work reliably
- claims, incidents, reserves, and workflows operate correctly
- dashboards, reports, OSHA outputs, and regulatory reports are generated accurately
- auditability, permissions, and data isolation are enforced
- AI-assisted behaviors are useful, explainable, and safe to operate with human review

## 3. System Under Test

The system under test includes:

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

## 4. Scope

### In Scope

- functional behavior of all prioritized modules and features
- test-tenant simulation capability using sample data
- tenant-specific label overrides and custom fields
- tenant-specific ingestion sources and file routing
- tenant data isolation using separate tables and separate schemas
- template schema validation and match status handling
- AI-assisted source-to-staging mapping suggestions
- dry-run staging validation without importing data
- claim creation, reserve display, and workflow routing
- dashboards, risk reports, OSHA outputs, and regulatory reports
- role-based access, audit trails, and tenant isolation

### Out of Scope

- external carrier, TPA, or regulator systems beyond interface validation and stubbing
- production volume benchmarking unless explicitly scheduled as performance testing
- long-term model retraining effectiveness beyond acceptance checks for current AI outputs

## 5. Test Strategy

Testing will be performed in layers:

### 5.1 Unit Testing

- backend services
- validation rules
- mapping logic
- scoring calculations
- report generation helpers
- tenant metadata resolution

### 5.2 Integration Testing

- ingestion flow from source channel to RMIS record creation
- sample data ingestion for all supported test-client entities in a test-tenant
- template schema lookup and validation
- AI mapping suggestion to approved mapping workflow
- dry-run staging validation
- workflow triggers and downstream task creation
- dashboard and report data assembly

### 5.3 System Testing

- end-to-end user scenarios across modules
- module interactions under realistic tenant configurations
- reporting and compliance outputs
- conversational query and response behavior

### 5.4 User Acceptance Testing

- business validation with sample tenant data
- end-to-end simulation using a dedicated test-tenant
- review of claims operations workflows
- review of reserve visibility and reporting
- review of OSHA and regulatory reporting outputs

### 5.5 Regression Testing

- core ingestion flows
- claims and incident operations
- reserve display
- tenant metadata behavior
- dashboards and reports
- audit and permission checks

## 6. Test Types

The following test types apply to the RMIS platform:

### Functional Testing

- claim creation and maintenance
- policy and reserve handling
- report generation
- workflow execution

### Validation Testing

- schema mismatch handling
- staging validation failures
- invalid field values
- incomplete source files

### Integration Testing

- source-system integration
- file routing
- mapping reuse
- report export pipelines

### Security Testing

- tenant isolation
- separate tenant schema and table isolation validation
- role-based access control
- restricted feature access
- unauthorized configuration changes

### Audit and Compliance Testing

- file movement history
- validation result logging
- reserve update history
- report generation traceability

### Usability Testing

- tenant-admin configuration workflows
- mapping review workflow
- dashboard readability
- report usability

### Performance and Reliability Testing

- large-file ingestion
- repeated source polling
- dashboard/report generation time
- retry and recovery behavior

### AI-Assisted Workflow Testing

- extraction confidence handling
- mapping suggestion confidence
- anomaly review outputs
- conversational answer quality and traceability

## 7. Test Environments

At minimum, the following environments are recommended:

### Development

- used for local and early integration testing

### QA / Test

- primary environment for system and regression testing
- connected to mock or non-production source integrations

### UAT

- business-facing tenant validation environment
- includes realistic tenant configuration and sample source files

## 8. Test Data Requirements

Test data should include:

- multiple tenants
- a dedicated test-tenant for simulation
- unique field-label overrides per tenant
- tenant-specific custom fields
- multiple ingestion channels including email and FTP/SFTP
- valid and invalid structured file templates
- different staging schemas by tenant
- claims across workers compensation, auto, property, and general liability
- reserve and payment examples
- incident and safety datasets
- OSHA and regulatory reporting datasets

### Required Test Data Sets

1. Valid structured import file matching tenant template
2. Compatible structured file with warning conditions
3. Failed template-schema input
4. Failed staging-validation input
5. Unstructured claim email with attachment
6. High-risk claim with fraud indicators
7. Claim with reserve updates and reserve history
8. OSHA-reportable incident set
9. Cross-tenant access denial scenarios
10. Multi-tenant database isolation set with tenant-specific schema/table records
11. End-to-end simulation set containing sample data for all supported test-client entities

## 9. Entry Criteria

Testing may begin when:

- approved requirements are available
- target build is deployed to the test environment
- test data and tenant configurations are loaded
- major environment blockers are resolved
- critical integrations are mocked or available

## 10. Exit Criteria

Testing may be considered complete when:

- all critical and high-priority test cases are executed
- all critical defects are resolved or formally accepted
- high-priority regression coverage passes
- core ingestion, claim, reserve, workflow, dashboard, and reporting flows pass
- tenant isolation, audit logging, and role enforcement are validated

## 11. Deliverables

Test deliverables include:

- approved test plan
- feature test case inventory
- test execution results
- defect log
- regression summary
- UAT sign-off summary
- test closure report

## 12. Roles and Responsibilities

### QA Team

- create and maintain test cases
- execute manual and automated tests
- log and retest defects

### Developers

- fix defects
- support unit and integration testing
- provide technical clarification for failures

### Product / Business Stakeholders

- validate requirements and expected business behavior
- participate in UAT
- approve final acceptance decisions

### Tenant / Client Representatives

- validate tenant-specific metadata, templates, and reports
- verify file layouts and operational workflows

## 13. Test Coverage By Module

### 13.1 Tenant Configuration and Metadata

- field display name overrides
- custom field setup
- UI rendering of tenant-specific metadata
- cross-tenant access restrictions

### 13.2 Data Ingestion and Source Integration

- email ingestion
- FTP/SFTP incoming monitoring
- processed folder movement
- error or rejected folder movement
- source metadata capture
- sample data ingestion for all supported test-client entities

### 13.3 Template, Mapping, and Staging Validation

- template match detection
- warning and fail outcomes
- AI mapping suggestions
- mapping approval and override
- dry-run staging validation
- no-import error reporting

### 13.4 Claims and Incident Management

- claim and incident creation
- document linking
- adjuster notes
- incident intake and mobile-capable flows

### 13.5 Policy and Coverage Management

- policy listing and details
- certificates
- policy erosion and deductible tracking
- coverage gap analysis

### 13.6 Reserve and Financial Management

- reserve record creation
- reserve amount display
- reserve history and reserve type display
- payment-related functions

### 13.7 Risk Intelligence and Scoring

- severity, fraud, compliance, and operational scoring
- overall risk banding
- anomaly identification

### 13.8 Workflow and Task Management

- task creation
- triggered workflow
- approvals
- escalations
- outbound notifications

### 13.9 Dashboards, Analytics, and Reporting

- dashboards
- charts and tables
- ad-hoc and scheduled reports
- export formats
- drill-down behavior

### 13.10 Environmental, Health, and Safety

- incident reporting
- corrective actions
- training/certification tracking
- OSHA data readiness

### 13.11 Additional Risk Modules

- fleet
- assets
- litigation
- contract tracking
- MMSEA where enabled

### 13.12 Conversational AI and User Experience

- natural-language claim search
- reserve and status responses
- conversational report generation

### 13.13 Security, Audit, and Operational Controls

- tenant isolation
- separate schema and separate table isolation by tenant
- role enforcement
- audit trail completeness
- duplicate-processing prevention
- simulation isolation between test-tenant and production-like tenants

## 14. Defect Management

Defects should be categorized by severity:

- Critical: prevents core business flow or causes data integrity/compliance failure
- High: major feature failure with no acceptable workaround
- Medium: important issue with workaround available
- Low: cosmetic, minor usability, or low-impact issue

Defect priorities should consider:

- business risk
- compliance impact
- tenant impact
- production exposure

## 15. Risks and Mitigations

### Risk

Tenant-specific variability increases configuration complexity.

### Mitigation

Use multi-tenant test data sets and regression suites per configuration type.

### Risk

Simulation data in a test-tenant may be confused with or leak into production-like tenant data.

### Mitigation

Require a dedicated test-tenant, explicit labeling of simulation data, tenant-scoped reporting checks, and isolation validation before release.

### Risk

Tenant data separation may be implemented incorrectly or bypassed by reporting and integration logic.

### Mitigation

Include explicit validation of separate tenant schemas, separate tables, cross-tenant denial scenarios, and tenant-scoped reporting outputs in every release cycle.

### Risk

AI mapping suggestions may be inconsistent across changed layouts.

### Mitigation

Require confidence thresholds, human approval, and mapping audit history.

### Risk

Schema validation and staging validation may diverge from real import behavior.

### Mitigation

Continuously compare dry-run results with controlled import outcomes in lower environments.

### Risk

Compliance reports may vary by jurisdiction or rule interpretation.

### Mitigation

Validate outputs with business and compliance stakeholders using known test scenarios.

## 16. Automation Recommendations

Automate first:

1. template schema validation
2. dry-run staging validation
3. mapping-rule reuse logic
4. reserve display and reserve-history checks
5. workflow triggers and escalations
6. report generation smoke tests
7. tenant-isolation checks
8. tenant schema and table isolation checks
9. test-tenant simulation smoke flow across supported entities

## 17. Traceability

Traceability should map:

- requirement to feature
- feature to test case
- test case to execution result
- execution result to defect when failed

Primary traceability artifacts:

- [RMIS-feature-requirements.csv](C:/inas-Code/semicolons2026/Requirements/RMIS-feature-requirements.csv)
- [RMIS-feature-test-cases.csv](C:/inas-Code/semicolons2026/Requirements/RMIS-feature-test-cases.csv)

## 18. Test Execution Summary Targets

Minimum recommended execution targets:

- 100% of critical and high-priority test cases
- 100% of cross-tenant security tests
- 100% of tenant schema and separate-table isolation tests
- 100% of test-tenant simulation tests
- 100% of ingestion validation tests
- 100% of reserve display tests
- 100% of OSHA and regulatory reporting tests
- regression execution for all changed modules before release
