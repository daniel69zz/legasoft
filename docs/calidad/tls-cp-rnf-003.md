# CP-RNF-003: TLS 1.2 o superior entre los puestos y la nube (SCRUM-14 · HU-T02, SCRUM-100 · HU-T02.2, SCRUM-105)

**Requisito:** RNF-003. La conexión con el API Gateway usa TLS 1.2 o superior; una conexión
sin TLS o con TLS 1.0/1.1 se rechaza o se redirige a HTTPS.

**Método:** inspección con `openssl s_client` y `curl` contra producción
(`farmacia.bell7738.com`). El tráfico entra por Cloudflare, que termina el TLS de cara al
cliente, así que la versión mínima se fija en **Cloudflare → SSL/TLS → Edge Certificates →
Minimum TLS Version = TLS 1.2**. Detrás, nginx (`deploy/vps/nginx-farmacia.conf`), el
Gateway (`src/backend/Gateway/Program.cs`) y el escritorio (`GatewayUrlPolicy`) también
limitan a TLS 1.2 y 1.3.

> Con OpenSSL 3 o superior hay que añadir `-cipher 'DEFAULT:@SECLEVEL=0'` a las pruebas de
> TLS 1.0/1.1. Sin esa opción es el propio cliente el que no ofrece esas versiones
> («no protocols available»), y la prueba parece pasar aunque el servidor las acepte.

## Ejecución

| Fecha | Ejecutó | Antes del ajuste | Después del ajuste | Resultado |
| --- | --- | --- | --- | --- |
| 03/12/2026, 21:27 (hora de Bolivia) | Luis Daniel Rojas Caceres | TLS 1.0 y 1.1 aceptados por Cloudflare | TLS 1.0 y 1.1 rechazados (alerta 70, *protocol version*) | **Aprobado** |

## Salida

```text
$ openssl s_client -connect farmacia.bell7738.com:443 -servername farmacia.bell7738.com -tls1 -cipher 'DEFAULT:@SECLEVEL=0'
error:0A00042E:SSL routines:ssl3_read_bytes:tlsv1 alert protocol version:ssl/record/rec_layer_s3.c:910:SSL alert number 70
$ openssl s_client -connect farmacia.bell7738.com:443 -servername farmacia.bell7738.com -tls1_1 -cipher 'DEFAULT:@SECLEVEL=0'
error:0A00042E:SSL routines:ssl3_read_bytes:tlsv1 alert protocol version:ssl/record/rec_layer_s3.c:910:SSL alert number 70
$ openssl s_client -connect farmacia.bell7738.com:443 -servername farmacia.bell7738.com -tls1_2
    Protocol  : TLSv1.2
    Cipher    : ECDHE-ECDSA-CHACHA20-POLY1305
$ openssl s_client -connect farmacia.bell7738.com:443 -servername farmacia.bell7738.com -tls1_3
    Protocol  : TLSv1.3
$ curl -sI http://farmacia.bell7738.com/health
HTTP/1.1 301 Moved Permanently
Location: https://farmacia.bell7738.com/health
```

La parte de bloqueo por intentos fallidos de SCRUM-14 se verifica con las pruebas
automatizadas de `IdentityApiTests` (5 intentos en 15 minutos → 15 minutos de bloqueo).
