📋 Internship & Job Application Tracker

A centralized backend platform built with ASP.NET Core Web API that helps students and job seekers manage, organize, monitor, and analyze their internship and job applications — all in one place.


🧩 The Problem

Job seekers often apply to dozens of opportunities across multiple platforms and end up with:


Lost or forgotten applications
Missed interview schedules and deadlines
Multiple resume versions with no organization
No measurable insights into their application strategy


This system solves all of that by providing a single, structured workflow from application to offer.


🚀 Features

Core


Authentication — Register, login, refresh tokens, password reset, multi-session management
Job Application Management — Create, update, archive, duplicate, and filter applications with full status lifecycle tracking
Application Workflow — 13-stage status pipeline (Draft → Applied → Interview → Offer → Accepted/Rejected) with enforced transition rules
Interview Tracking — Schedule, update, cancel, and record results for all interview rounds
Resume Manager — Upload and manage multiple CV versions (General, Backend, Internship, Full-Time), set a default, and tag per application
Reminder System — Custom, interview, follow-up, and deadline reminders delivered via Email, Push, and In-App notifications
Notes System — Personal, interview, and company-level notes
Job Bookmarking — Save, tag, and track deadlines for jobs you haven't applied to yet


Insights


Dashboard — Real-time widgets: total applications, acceptance rate, upcoming interviews, average response time, top sources
Analytics Module — Application funnel, interview conversion rates, monthly growth, source efficiency, resume performance, and time-to-offer charts
Export — Download your data as PDF, CSV, or Excel


Admin


User management, activity logs, error monitoring, and system statistics


🏗️ Architecture

Built with Clean Architecture and SOLID principles, organized into four layers:

JobTracker/
├── src/
│   ├── JobTracker.Domain/           # Entities, enums, value objects, domain events
│   ├── JobTracker.Application/      # Use cases, CQRS handlers, DTOs, validators
│   ├── JobTracker.Infrastructure/   # EF Core, repositories, services, background jobs
│   └── JobTracker.API/              # Controllers, middleware, entry point
└── tests/
    ├── JobTracker.UnitTests/
    ├── JobTracker.IntegrationTests/
    └── JobTracker.ApiTests/

Patterns Used


CQRS + MediatR — Every use case is a dedicated Command or Query handler
Generic Repository + Unit of Work — Unified, reusable data access across all entities
Pipeline Behaviors — Validation, logging, and auditing via MediatR pipeline



🛠️ Tech Stack

LayerTechnologyFrameworkASP.NET Core Web APIORMEntity Framework CoreAuthJWT + Refresh TokensCQRSMediatRValidationFluentValidationMappingAutoMapperBackground JobsHangfireDatabaseSQL ServerContainerizationDockerCI/CDGitHub ActionsCloudAzure


🔐 Security


JWT Authentication with Refresh Token rotation
Role-Based Access Control (RBAC)
Password hashing
Rate limiting
Input and file validation (resume max 10 MB)
Audit logging on all updates
HTTPS enforced



📊 Application Status Lifecycle

Draft → Saved → Applied → UnderReview → OnlineAssessment
     → Assignment → TechnicalInterview → HRInterview
     → FinalInterview → Offer → Accepted
                                      ↘ Rejected / Withdrawn


Business Rules: No backward transitions. An Offer requires a completed interview stage. Rejected applications are locked.




📦 API Overview

ResourceEndpointsAuthPOST /api/auth/register, login, logout, refreshApplicationsGET / POST / PUT / DELETE /api/applicationsInterviewsGET / POST / PUT /api/interviewsResumesGET / POST / DELETE /api/resumesDashboardGET /api/dashboardAnalyticsGET /api/analyticsExportGET /api/export

👤 Author

Khaled Mohamed
Backend Developer — ASP.NET Core


📄 License

This project is for educational and portfolio purposes.
