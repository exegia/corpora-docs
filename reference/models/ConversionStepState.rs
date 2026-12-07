/// State of a conversion pipeline step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ConversionStepState {
    /// `pending`
    #[serde(rename = "pending")]
    Pending,
    /// `active`
    #[serde(rename = "active")]
    Active,
    /// `completed`
    #[serde(rename = "completed")]
    Completed,
    /// `failed`
    #[serde(rename = "failed")]
    Failed,
}
