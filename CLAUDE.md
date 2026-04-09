# Connect — Project Brief for Claude Code

## What is Connect?
A placeholder name for a social video chat and matchmaking platform targeting the South African market. The real name will be determined later and find-replaced across the solution.

## Vision
A multi-phase platform:
- **Phase 1 (Build now):** Live video chat with a token economy and incentivised female hosts
- **Phase 2 (Later):** Tinder-style matchmaking and dating
- **Phase 3 (Future):** Premium subscriptions, virtual gifting, live streaming

## Target Market
- South Africa first (English-dominant, mature payment infrastructure)
- Expand to broader African markets later

---

## Business Model
- Male users purchase tokens to start video sessions with female hosts
- Tokens drain in real time during sessions
- Shuffle mechanic: users can skip to the next host when tokens run out or at will
- Female hosts earn a share of tokens spent on their sessions
- Hosts withdraw earnings via bank transfer

---

## Tech Stack
- **Backend:** .NET 10 (C#), clean/layered architecture
- **Database:** MSSQL (SQL Server)
- **Frontend:** ASP.NET MVC PWA (no app store dependency for V1)
- **Video:** Managed WebRTC — Daily.co or 100ms (do NOT build WebRTC from scratch)
- **Payments:** PayFast or Peach Payments + Ozow for SA market
- **File Storage:** Cloudflare R2 (S3-compatible, no egress fees)
- **Auth:** OAuth (Google, Apple, Facebook) + DOB collection on onboarding

---

## Solution Structure
```
Connect.sln
├── Connect.Core       — Domain models, interfaces, enums (classlib)
├── Connect.Data       — EF Core, repositories, migrations (classlib)
├── Connect.Api        — REST API (webapi)
├── Connect.Web        — MVC PWA frontend (mvc)
└── Connect.Worker     — Background jobs: token expiry, match suggestions, payouts (worker)
```

### Architecture Rules
- Clean/layered: Core → Data → Api/Web/Worker
- Dependency injection throughout
- Async patterns everywhere
- Stored-procedure-only for writes (mirrors AccessManager pattern)
- ApiClient in Web proxies all API calls — browser never hits API directly

---

## Database Design Principles
- Rich `User` + `UserProfile` tables from day one (supports both Phase 1 and Phase 2)
- `UserPhoto` table — separate, with moderation flag (`IsApproved`), max 6 photos per user
- `UserSocialLink` table — Platform enum (Instagram, TikTok, Twitter, etc) + URL
- UTC datetime storage
- Multi-tenant ready (SiteID pattern, similar to AccessManager)

### Core Tables (to be fully designed)
- `Users` — auth identity, role (Viewer/Host/Admin), DOB, gender, location
- `UserProfiles` — bio, preferences, IsHost, IsApproved (host verification)
- `UserPhotos` — ImageUrl, SortOrder, IsProfilePhoto, IsApproved (moderation), UploadedAt
- `UserSocialLinks` — Platform, Url
- `Tokens` — purchases, balances, transactions
- `Sessions` — video sessions, token spend, duration
- `HostEarnings` — per-session earnings, payout requests, payout status
- `WithdrawalRequests` — host bank details, amount, status

---

## Authentication & Age Verification
- OAuth: Google, Apple, Facebook (TikTok deferred)
- DOB collected at onboarding — self-declaration + checkbox for viewers
- Host verification: manual ID upload reviewed before account is approved
- No Smile Identity for V1 (budget constraint) — upgrade later

---

## Image Moderation
- All uploaded photos start with `IsApproved = false`
- Admin reviews manually before photos go public
- Manual review is acceptable at small scale — upgrade to automated later

---

## Key Decisions Already Made
- PWA over native app for V1 — skip app store headaches
- Daily.co or 100ms for video — managed infra saves months of work
- PayFast + Ozow for SA payments
- Cloudflare R2 for image storage
- No TikTok OAuth for V1
- Placeholder name "Connect" — real brand name TBD (checking availability)

---

## What Still Needs to Be Done
1. ✅ Solution structure scaffolded
2. ⬜ Git repo created and pushed to GitHub
3. ✅ Full database schema designed and EF Core models created
4. ✅ Project references wired (Core ← Data ← Api/Web/Worker)
5. ✅ Base infrastructure: DI setup, DbContext, connection strings
6. ✅ Auth: OAuth integration + JWT session management
7. ✅ Token purchase flow (PayFast integration)
8. ✅ Video session management (Daily.co API integration)
9. ✅ Host onboarding + ID upload flow
10. ✅ Admin moderation panel (photo approval, host approval)
11. ✅ Host earnings + withdrawal request flow
12. ✅ PWA frontend shell (ASP.NET MVC, Tailwind, Daily.co JS SDK)
13. ✅ Session recording (Daily.co cloud recording, 90-day retention, cleanup worker)

---

## Developer Notes
- Solo developer (Tshepo) — ruthless scope discipline required
- V1 goal: working token-based video chat with host earnings. Nothing else.
- No gifts, no fancy matching, no notifications system until Phase 1 is live
- Use MudBlazor or Tailwind UI kit — do not spend weeks on design
- Estimated V1 timeline: 6–10 weeks evenings/weekends

---

## Next Immediate Step
Design the full database schema covering:
Users, UserProfiles, UserPhotos, UserSocialLinks, Tokens, TokenTransactions, Sessions, HostEarnings, WithdrawalRequests
