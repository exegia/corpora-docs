/// Owner-scoped export of a Doc4CF operation on an immutable source archive.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Doc4cfReport {
    /// Digest of the worker version, input archive and operation options.
    pub cache_key: String,
    /// SHA-256 of the input ZIP bytes.
    pub source_digest: String,
    /// Doc4CF operation used to create the export.
    pub operation: String,
    /// Base64-encoded ZIP containing the portable report files.
    pub archive_base64: String,
    /// TEI validation outcome when applicable.
    pub validation_passed: Option<bool>,
}
