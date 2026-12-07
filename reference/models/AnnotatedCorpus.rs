/// Corpus with an inline annotation layer.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct AnnotatedCorpus {
    /// Envelope version; supported version is ANNOTATED_CORPUS_VERSION.
    pub format_version: String,
    /// Complete corpus tree.
    pub corpus: Corpus,
    /// Inline layer including its original provenance.
    pub annotations: Vec<InlineAnnotation>,
}
