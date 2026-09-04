// Stub for unitytls_ssl_set_client_transport_id
// Unity 6 WebGL TLSModule references this symbol but no native .a library defines it.
// This no-op stub satisfies wasm-ld so the build links successfully.
// The function is never actually called at runtime on WebGL (networking goes through JS).

struct unitytls_tlsctx;

extern "C" {
    void unitytls_ssl_set_client_transport_id(
        unitytls_tlsctx* ctx,
        const unsigned char* id,
        unsigned long len) {
        // intentionally empty — WebGL does not use native TLS
    }
}
