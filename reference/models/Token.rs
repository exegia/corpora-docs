/// A single token with its exact trailing separator.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Token {
    /// Token text without normalization.
    pub text: String,
    /// Exact following whitespace or punctuation.
    pub after: String,
}
