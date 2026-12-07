/// Neutral representation of source inline markup.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct InlineMarkup {
    /// Neutral semantic classification of source inline markup.
    pub kind: InlineKind,
    /// Source attributes with namespace-qualified keys; values are not resolved.
    pub attributes: Vec<Property>,
}
