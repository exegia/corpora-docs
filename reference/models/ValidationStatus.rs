/// Post-conversion validation verdict.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ValidationStatus {
    /// `running`
    #[serde(rename = "running")]
    Running,
    /// `valid`
    #[serde(rename = "valid")]
    Valid,
    /// `invalid`
    #[serde(rename = "invalid")]
    Invalid,
    /// `skipped`
    #[serde(rename = "skipped")]
    Skipped,
}
