# MatesUp - Legacy .NET Monolith (`Matesup_dotnet_legacy`)

## Overview

**MatesUp** is a social networking, community chatroom, and real-time messaging platform. This repository contains the historical, monolithic foundation of the application built on the **.NET Framework 4.6.1**, **ASP.NET MVC 5**, **Entity Framework 6**, and **AngularJS 1.x**, serving as the architectural reference predecessor to the modernized .NET Core REST API (`Matesup_Core_Api`) and Angular SPA (`MatesUp_Angular_App`).

---

## Architectural Diagram

```mermaid
flowchart TD
    subgraph Solution ["IPROGS.MATESUP.sln (.NET Framework 4.6.1)"]
        subgraph Web ["Iprogs.Matesup.ExchangeProviderAPI (MVC 5 + Web API)"]
            Controllers["Controllers (Chat, Account, Home, Locker, Manage)"]
            Services["Services (ChatRoomService, ChatService, UserService)"]
            EDMX["Entity Framework 6.2 (MatesupMasterModel.edmx)"]
            Frontend["Razor Views + AngularJS 1.x + Material Kit"]
        end
        subgraph Models ["Iprogs.Matesup.Models"]
            DTOs["Shared DTOs & Contracts (Chat, User, Room, Common)"]
        end
        subgraph DB ["Iprogs.Matesup.ExchangeProviderAPI.Database"]
            SSDT["SSDT .sqlproj (Tables, Schemas - SQL Server 2016)"]
        end
    end

    Controllers --> Services
    Services --> EDMX
    Services --> DTOs
    Controllers --> DTOs
    EDMX -.-> SSDT
```

---

## Solution Structure & Projects

The Visual Studio solution (`IPROGS.MATESUP.sln`) organizes the codebase across three main projects alongside solution folders reflecting multi-platform client targets (Cordova, Android, iOS, Windows):

### 1. `Iprogs.Matesup.ExchangeProviderAPI` *(Main Web Application)*
* **Type**: ASP.NET MVC 5.2.4 & ASP.NET Web API 2.0 Web Application.
* **Target Runtime**: `.NET Framework 4.6.1` (C# 6.0).
* **Hosting**: IIS / IIS Express with SSL support (configured on port `30000`).
* **Key Components**:
  * **Controllers**: `AccountController`, `ChatController`, `ChatRoomController`, `HomeController`, `LockerController`, `ManageController`, `CommonController`.
  * **Domain Services**: `ChatRoomService` (~63KB business logic), `ChatService`, `UserService`, `ContextService`, `LogService`.
  * **Data Access**: Entity Framework 6 Database-First via `MatesupMasterModel.edmx` and T4 code-generation templates (`.tt`).
  * **Client SPA Layer**: AngularJS 1.x controllers in `/Scripts/AppScripts/` managing the real-time client UI.

### 2. `Iprogs.Matesup.Models` *(Shared Class Library)*
* **Type**: C# Class Library (`.NET Framework 4.6.1`).
* **Role**: Defines serialized Data Transfer Objects (DTOs) and Data Contracts (`[DataContract]` / `[DataMember]`):
  * `ChatModels.cs`: `ChatMasterDTO`, `ChatMasterAttachmentsDTO`.
  * `ChatRoomModels.cs`: `ChatRoomMasterDTO`, `ChatRoomUserMappingDTO`.
  * `UserModels.cs`: `UserProfileMasterDTO`, `UserPicsDTO`.
  * `CommonModels.cs`: Geographical and demographic lookups (`LookupCityDTO`, `LookupStateDTO`, etc.).
  * `Constants.cs`: System constants, enums, and default flags.

### 3. `Iprogs.Matesup.ExchangeProviderAPI.Database` *(Database Project)*
* **Type**: SQL Server Data Tools (SSDT) project (`.sqlproj`).
* **Target Platform**: Microsoft SQL Server 2016 (`Sql130DatabaseSchemaProvider`).
* **Contents**: Declarative table schema scripts, indexes, and foreign keys (`AspNetUsers`, `ChatMaster`, `ChatRoomMaster`, `UserProfileMaster`, `ActiveUsers`, `ChatRoomUserMapping`).

---

## Technology Stack

| Layer / Concern | Technology | Description |
| :--- | :--- | :--- |
| **Language & Platform** | C# 6.0 / .NET Framework 4.6.1 | Visual Studio 2017/2019/2022 project format. |
| **Web Presentation** | ASP.NET MVC 5.2.4 + Web API 2.0 | Hybrid server-rendered Razor views and JSON API endpoints. |
| **Authentication & Identity** | ASP.NET Identity 2.0 + OWIN 4.1.0 | Forms/Cookie auth, local membership, and OAuth providers (Google, Facebook, Twitter, Microsoft). |
| **ORM / Data Access** | Entity Framework 6.2 (Database-First) | EDMX model with mapped table-valued functions and stored procedures. |
| **Database Engine** | Microsoft SQL Server | Relational persistence with SQL Server session state management. |
| **Frontend Framework** | AngularJS 1.x (v1.7) | Client-side reactive SPA controllers (`Arena`, `ChatRoom`, `MyChats`, `MyRooms`, `Locker`, `Search`). |
| **UI Toolkit & Styling** | Bootstrap 4 + Material Kit | Material Design styling, Summernote WYSIWYG editor, and custom responsive layouts. |
| **Utilities & Security** | AutoMapper 7.0, HtmlAgilityPack, BotDetect | Object mapping, HTML message sanitization, and CAPTCHA challenge security. |

---

## Core Domain Capabilities

1. **Chat Rooms & Communities**:
   * Multi-tiered room discovery: Public, Private, Trending, and Searchable chatrooms.
   * Room administration, ownership, member permissions, blacklists (`ChatRoomBlockedUsers`), and user mapping.
2. **Real-Time & Direct Messaging**:
   * Rich HTML message processing and validation.
   * Inline reply threading (`ReplyTo`) and binary image attachment storage (`ChatMasterAttachments`).
3. **MatesUp Arena & Megaphone Broadcasts**:
   * Global announcement system (`MegaPhoneMaster`, `MatesUpArenaAnnouncement`) broadcasting alerts across the platform.
4. **User Profile & Locker**:
   * Extended user profiles (`UserProfileMaster`) with biographical details, geographic lookup metadata, and binary storage for avatars and cover photos.
5. **Presence & Social Graph**:
   * Active user presence tracking (`ActiveUsers`, `UpdateLastActiveByUserId`) and follower relationships (`FollowersMaster`).

---

## Historical Notes & Reference Role

* **Pre-Modernization Reference**: Serves as the complete behavioral, algorithmic, and data-schema specification for feature parity checks against the modern `Matesup_Core_Api` and Angular frontend.
* **TFS / VSTS Integration**: Contains legacy Team Foundation Version Control mappings to `https://iprogssolutions.visualstudio.com/defaultcollection`.