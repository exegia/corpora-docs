/// Client-side conversion tracking (corpora-py UploadStatus).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ConversionStatus {
    /// `uploading`
    #[serde(rename = "uploading")]
    Uploading,
    /// `queued`
    #[serde(rename = "queued")]
    Queued,
    /// `converting`
    #[serde(rename = "converting")]
    Converting,
    /// `validating`
    #[serde(rename = "validating")]
    Validating,
    /// `ready`
    #[serde(rename = "ready")]
    Ready,
    /// `success`
    #[serde(rename = "success")]
    Success,
    /// `error`
    #[serde(rename = "error")]
    Error,
}
