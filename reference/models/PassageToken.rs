/// Token within a passage.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct PassageToken {
    /// Token text.
    pub text: String,
    /// Following whitespace or punctuation.
    pub after: String,
    /// Node number.
    pub node: Option<i64>,
}
