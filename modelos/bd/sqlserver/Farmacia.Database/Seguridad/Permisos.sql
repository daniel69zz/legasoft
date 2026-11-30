GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[identity] TO [identity_svc];
GO
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[inventory] TO [business_svc];
GO
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[sales] TO [business_svc];
GO
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[cash] TO [business_svc];
GO
-- La bitácora solo admite lectura e inserción.
GRANT SELECT, INSERT ON SCHEMA::[audit] TO [business_svc];
GO
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[sync] TO [sync_svc];
GO
-- Lectura para reportes consolidados que cruzan dominios.
GRANT SELECT ON SCHEMA::[sales] TO [reporting_ro];
GO
GRANT SELECT ON SCHEMA::[inventory] TO [reporting_ro];
GO
GRANT SELECT ON SCHEMA::[cash] TO [reporting_ro];
GO
GRANT SELECT ON SCHEMA::[audit] TO [reporting_ro];
GO
