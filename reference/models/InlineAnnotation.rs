/// An inline markup annotation anchored to a corpus location, with provenance.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct InlineAnnotation {
    /// Anchored corpus location; requires a block node and range.
    pub target: Reference,
    /// The inline markup payload.
    pub value: InlineMarkup,
    /// Origin of this annotation.
    pub provenance: Provenance,
}
