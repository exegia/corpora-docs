/// Verdict of the post-conversion validation (corpora-py POST /validate).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ValidationOutcome {
    /// Validation verdict.
    pub status: ValidationStatus,
    /// Failure reasons.
    pub reasons: Option<Vec<String>>,
    /// Raw CorpusStats (max_slot, node_types, node_features, edge_features).
    pub stats: Option<std::collections::BTreeMap<String, i64>>,
}
