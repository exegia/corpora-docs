/// Reference to external evidence; never fetched by this crate.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Source {
    /// Opaque source locator.
    pub locator: String,
    /// Human-readable source description.
    pub description: Option<String>,
    /// Source format label, such as tei or epub; extensible, not a parser registry.
    pub format: Option<String>,
}
