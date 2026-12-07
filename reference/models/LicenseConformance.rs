/// Open Definition / OSD review verdict.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum LicenseConformance {
    /// `not reviewed`
    #[serde(rename = "not reviewed")]
    NotReviewed,
    /// `approved`
    #[serde(rename = "approved")]
    Approved,
    /// `rejected`
    #[serde(rename = "rejected")]
    Rejected,
}
