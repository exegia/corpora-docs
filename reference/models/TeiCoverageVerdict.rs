/// Versioned TEI feature coverage check bound to an inventory source digest.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct TeiCoverageVerdict {
    /// Version of the Corpora verdict format.
    pub schema_version: String,
    /// Whether all TEI coverage rules passed.
    pub passed: bool,
    /// Digest measured by the feature inventory.
    pub source_sha256: String,
    /// Feature name, expected coverage and observed measurements for each violation.
    pub findings: Vec<std::collections::BTreeMap<String, serde_json::Value>>,
}
