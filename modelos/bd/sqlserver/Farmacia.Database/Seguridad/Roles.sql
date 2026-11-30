-- Un rol por servicio y cada uno escribe solo en sus esquemas (ADR-005).
CREATE ROLE [identity_svc] AUTHORIZATION [dbo];
GO
CREATE ROLE [business_svc] AUTHORIZATION [dbo];
GO
CREATE ROLE [sync_svc] AUTHORIZATION [dbo];
GO
CREATE ROLE [reporting_ro] AUTHORIZATION [dbo];
GO
