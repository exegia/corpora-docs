/// Lifecycle status of a licence.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum LicenseStatus {
    /// `active`
    #[serde(rename = "active")]
    Active,
    /// `retired`
    #[serde(rename = "retired")]
    Retired,
    /// `superseded`
    #[serde(rename = "superseded")]
    Superseded,
}
