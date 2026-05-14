# RMIS Team Allocation Plan

## By Phase

### P1 Platform Security and Tenant Isolation
- Modules in phase: Security Audit and Operational Controls, Tenant Configuration and Metadata
- Angular UI focus: Tenant Configuration and Metadata
- C# API focus: Security Audit and Operational Controls, Tenant Configuration and Metadata
- Database focus: Security Audit and Operational Controls, Tenant Configuration and Metadata
- Selenium focus: Security Audit and Operational Controls, Tenant Configuration and Metadata with priority on regression for newly delivered screens

### P2 Tenant Metadata and User Administration
- Modules in phase: Tenant Configuration and Metadata
- Angular UI focus: Tenant Configuration and Metadata
- C# API focus: Tenant Configuration and Metadata
- Database focus: Tenant Configuration and Metadata
- Selenium focus: Tenant Configuration and Metadata with priority on regression for newly delivered screens

### P3 Test Tenant and Test Data Simulation
- Modules in phase: Data Ingestion and Source Integration, Tenant Configuration and Metadata
- Angular UI focus: Tenant Configuration and Metadata
- C# API focus: Data Ingestion and Source Integration, Tenant Configuration and Metadata
- Database focus: Data Ingestion and Source Integration, Tenant Configuration and Metadata
- Selenium focus: Data Ingestion and Source Integration, Tenant Configuration and Metadata with priority on regression for newly delivered screens

### P4 Ingestion Channel Foundation
- Modules in phase: Data Ingestion and Source Integration, Security Audit and Operational Controls
- Angular UI focus: Minimal
- C# API focus: Data Ingestion and Source Integration, Security Audit and Operational Controls
- Database focus: Data Ingestion and Source Integration, Security Audit and Operational Controls
- Selenium focus: Data Ingestion and Source Integration, Security Audit and Operational Controls with priority on regression for newly delivered screens

### P5 Template Mapping and Validation
- Modules in phase: Template Mapping and Staging Validation
- Angular UI focus: Minimal
- C# API focus: Template Mapping and Staging Validation
- Database focus: Template Mapping and Staging Validation
- Selenium focus: Template Mapping and Staging Validation with priority on regression for newly delivered screens

### P6 Core Claims and Incident Operations
- Modules in phase: Claims and Incident Management
- Angular UI focus: Claims and Incident Management
- C# API focus: Claims and Incident Management
- Database focus: Claims and Incident Management
- Selenium focus: Claims and Incident Management with priority on regression for newly delivered screens

### P7 Policy Reserve and Financial Operations
- Modules in phase: Policy and Coverage Management, Reserve and Financial Management
- Angular UI focus: Policy and Coverage Management, Reserve and Financial Management
- C# API focus: Policy and Coverage Management, Reserve and Financial Management
- Database focus: Policy and Coverage Management, Reserve and Financial Management
- Selenium focus: Policy and Coverage Management, Reserve and Financial Management with priority on regression for newly delivered screens

### P8 Workflow Task and Queue Operations
- Modules in phase: Workflow and Task Management
- Angular UI focus: Workflow and Task Management
- C# API focus: Workflow and Task Management
- Database focus: Minimal
- Selenium focus: Workflow and Task Management with priority on regression for newly delivered screens

### P9 EHS and Compliance Operations
- Modules in phase: Environmental Health and Safety
- Angular UI focus: Environmental Health and Safety
- C# API focus: Environmental Health and Safety
- Database focus: Minimal
- Selenium focus: Environmental Health and Safety with priority on regression for newly delivered screens

### P10 Dashboards Reports and Admin Analytics
- Modules in phase: Dashboards Analytics and Reporting
- Angular UI focus: Dashboards Analytics and Reporting
- C# API focus: Dashboards Analytics and Reporting
- Database focus: Dashboards Analytics and Reporting
- Selenium focus: Dashboards Analytics and Reporting with priority on regression for newly delivered screens

### P11 Risk Intelligence and Advanced Analytics
- Modules in phase: Risk Intelligence and Scoring
- Angular UI focus: Minimal
- C# API focus: Risk Intelligence and Scoring
- Database focus: Risk Intelligence and Scoring
- Selenium focus: Risk Intelligence and Scoring with priority on regression for newly delivered screens

### P12 Additional Risk Modules and Conversational Experience
- Modules in phase: Additional Risk Modules, Conversational AI and User Experience, Tenant Configuration and Metadata
- Angular UI focus: Additional Risk Modules, Conversational AI and User Experience, Tenant Configuration and Metadata
- C# API focus: Additional Risk Modules, Conversational AI and User Experience, Tenant Configuration and Metadata
- Database focus: Tenant Configuration and Metadata
- Selenium focus: Additional Risk Modules, Conversational AI and User Experience, Tenant Configuration and Metadata with priority on regression for newly delivered screens

## Recommended Working Pattern

- Angular UI developers should own workspace screens, admin screens, dashboards, and conversational UI.
- C# API developers should own auth, tenant isolation, ingestion, validation, claims, workflow, reporting, and integration services.
- Database developers should own tenant schema strategy, metadata tables, staging schemas, reporting views, and query tuning.
- Selenium automation engineers should begin smoke coverage in each phase and expand into regression and persona-based coverage.