/// Severity of a conversion log line.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum LogTone {
    /// `info`
    #[serde(rename = "info")]
    Info,
    /// `success`
    #[serde(rename = "success")]
    Success,
    /// `error`
    #[serde(rename = "error")]
    Error,
}
