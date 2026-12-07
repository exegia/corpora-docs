/// State of a conversion pipeline step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ConversionStep {
    /// Step identifier.
    pub id: ConversionStepId,
    /// Display title.
    pub title: String,
    /// Current state.
    pub state: ConversionStepState,
    /// Step logs.
    pub logs: Vec<ConversionLog>,
}
