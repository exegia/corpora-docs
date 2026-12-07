/// Processing status of a corpus document.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum DocumentStatus {
    /// `uploaded`
    #[serde(rename = "uploaded")]
    Uploaded,
    /// `converted`
    #[serde(rename = "converted")]
    Converted,
}
