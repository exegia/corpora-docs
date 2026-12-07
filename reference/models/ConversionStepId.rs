/// Conversion pipeline step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ConversionStepId {
    /// `receive`
    #[serde(rename = "receive")]
    Receive,
    /// `validate`
    #[serde(rename = "validate")]
    Validate,
    /// `convert`
    #[serde(rename = "convert")]
    Convert,
    /// `index`
    #[serde(rename = "index")]
    Index,
}
