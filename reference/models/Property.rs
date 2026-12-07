/// Ordered, repeatable descriptive property.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Property {
    /// Namespaced property key.
    pub key: String,
    /// Textual descriptive value; structured analysis belongs in typed annotations.
    pub value: String,
}
