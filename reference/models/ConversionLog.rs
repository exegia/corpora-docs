/// Log entry emitted by a conversion step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ConversionLog {
    /// Pipeline step.
    pub step: ConversionStepId,
    /// Log message.
    pub text: String,
    /// Severity level.
    pub tone: LogTone,
}
