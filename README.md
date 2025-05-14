# WildGrowth Project

This project is a software application called WildGrowth, designed as a companion tool for the popular MMORPG, **Lost Ark**. Lost Ark is an action-packed game focused on PvE (Player versus Environment) exploration, questing, and challenging endgame raids and dungeons.

WildGrowth aims to enhance the Lost Ark player experience by providing the following key features:

*   **Roster Management**: Users can register their in-game characters to build and manage their roster within the application.
*   **Guild Integration**: Players can join and manage guilds, facilitating coordination and social interaction with friends and guildmates.
*   **Raid Tracker**: A weekly raid tracker allows users to monitor their completed raids for each character. This helps players keep track of their progress and rewards.
*   **Automated Weekly Reset**: The raid tracker automatically resets each week based on user-defined preferences, aligning with Lost Ark's weekly reset schedules for in-game activities.

## Folder Structure

The workspace is organized into the following main folders:

-   **eng/**: Contains engineering-related files, such as CI/CD pipelines, infrastructure as code (IaC) configurations, and possibly other engineering or build-system related assets.
    -   `WildGrowth.Archives/`: Likely holds archived materials, design documents, or assets.
    -   `WildGrowth.CICD/`: Contains Continuous Integration and Continuous Deployment pipeline definitions and scripts.
    -   `WildGrowth.IaC/`: Holds Infrastructure as Code files, likely using Bicep, for deploying the application's infrastructure.
-   **src/**: Contains the source code for the application, typically organized by modules or layers.
    -   `WildGrowth.AccessManagement/`: Source code related to access management and authorization.
    -   `WildGrowth.Api/`: Source code for the API layer of the application.
    -   `WildGrowth.Application/`: Source code for the application logic and services.
    -   `WildGrowth.BusinessEvents/`: Source code related to handling business events.
    -   `WildGrowth.Client/`: Contains the client-side or frontend application.
    -   `WildGrowth.Domain/`: Source code for the core domain model and business logic.
    -   `WildGrowth.Infrastructure/`: Source code for infrastructure-related concerns like database access, external service integrations, etc.
-   **tests/**: Contains various types of tests for the application.
    -   `WildGrowth.Infrastructure.Tests/`: Tests specifically for the infrastructure components.
    -   `WildGrowth.Tests.Tools/`: Utility code or tools used for testing.
-   **wiki/**: Contains documentation, architectural diagrams, and other project-related information.
    -   `WildGrowth.Architecture/`: Documentation related to the project's architecture.
    -   `WildGrowth.Backend/`: Documentation specific to the backend components.
    -   `WildGrowth.Frontend/`: Documentation specific to the frontend components.
    -   `WildGrowth.Infrastructure/`: Documentation related to the project's infrastructure.
    -   `WildGrowth.Techniques/`: Documentation on various techniques or patterns used in the project.

## Built With

This project is built using a combination of modern technologies and frameworks.

**Backend (src/WildGrowth.Api):**

*   **.NET:** The core framework for building the API.
*   **ASP.NET Core:** For building web APIs.
*   **Entity Framework Core:** For data access, specifically with Azure Cosmos DB.
*   **Azure Services:**
    *   Azure App Configuration: For managing application settings.
    *   Azure Data Tables: For structured NoSQL data storage.
    *   Azure Web PubSub: For real-time messaging capabilities.
    *   Azure Monitor & OpenTelemetry: For observability and monitoring.
    *   Azure AD B2C (via Microsoft.Identity.Web): For authentication.
*   **FluentValidation:** For request validation.
*   **MediatR:** (Likely, based on common patterns with .NET and CQRS structure often seen with `Application` projects) For implementing CQRS pattern.

**Frontend (src/WildGrowth.Client/wildgrowth-client):**

*   **React:** A JavaScript library for building user interfaces.
*   **TypeScript:** For static typing in JavaScript.
*   **Vite:** A fast build tool and development server.
*   **Redux Toolkit:** For state management.
*   **Material-UI (MUI):** A popular React UI framework for components.
*   **TanStack React Query:** For data fetching, caching, and synchronization.
*   **Axios:** A promise-based HTTP client.
*   **Tailwind CSS:** A utility-first CSS framework.
*   **Microsoft Authentication Library (MSAL) for React:** For integrating with Azure AD B2C for authentication.

**Infrastructure as Code (eng/WildGrowth.IaC):**

*   **Bicep:** For declaratively defining and deploying Azure infrastructure.

**CI/CD (eng/WildGrowth.CICD):**

*   **Azure DevOps Pipelines:** For continuous integration and continuous deployment.

## Getting Started

To get started with developing or running different parts of the WildGrowth application, please refer to the specific README files in their respective project folders:

-   **Backend API**: For instructions on how to run and configure the API, see the [WildGrowth API README](src/WildGrowth.Api/README.md).
-   **Frontend Client**: For instructions on how to run and configure the client application, see the [WildGrowth Client README](src/WildGrowth.Client/wildgrowth-client/README.md).

## Deployment

This project utilizes Azure DevOps for its Continuous Integration and Continuous Deployment (CI/CD) processes. The pipeline definitions and related scripts are managed within the `eng/WildGrowth.CICD/` folder.

The key pipelines include:
-   `ci.pipeline.yml`: Handles the continuous integration process, such as building and testing the application on each commit.
-   `release-api.pipeline.yml`: Manages the deployment of the backend API.
-   `release-client.pipeline.yml`: Manages the deployment of the frontend client application.
-   `release-infra.pipeline.yml`: Manages the deployment of infrastructure components.
-   `release-assets.pipeline.yml`: Manages the deployment of other assets.

For detailed information on the pipeline configurations, triggers, and steps, please refer to the YAML files and scripts within the [eng/WildGrowth.CICD/](eng/WildGrowth.CICD/) directory.

## Contact

For any questions or inquiries regarding the WildGrowth project, please feel free to reach out to the development team:

-   Guillaume Lor: <guillaume.lor@exakis-nelite.com>
-   Max Manin: <max.manin@example.com> (Replace with actual email)
