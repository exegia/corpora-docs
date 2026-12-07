/// Text passage from a corpus.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusPassage {
    /// Passage reference.
    #[serde(rename = "ref")]
    pub r#ref: String,
    /// Plain text.
    pub text: String,
    /// Node number.
    pub node: Option<i64>,
    /// Tokenized form.
    pub tokens: Option<Vec<PassageToken>>,
}
