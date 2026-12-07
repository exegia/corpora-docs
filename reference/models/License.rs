/// Licence catalog entry.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct License {
    /// SPDX or custom identifier.
    pub id: String,
    /// Licence title.
    pub title: String,
    /// Reference URL.
    pub url: Option<String>,
    /// Applies to content.
    pub domain_content: bool,
    /// Applies to data.
    pub domain_data: bool,
    /// Applies to software.
    pub domain_software: bool,
    /// Licence family (CC, GPL, ...).
    pub family: Option<String>,
    /// Maintaining organization.
    pub maintainer: Option<String>,
    /// Lifecycle status.
    pub status: LicenseStatus,
    /// Generic licence flag.
    pub is_generic: bool,
    /// Previous identifiers.
    pub legacy_ids: Option<Vec<String>>,
    /// Open Definition conformance.
    pub od_conformance: Option<LicenseConformance>,
    /// Open Source Definition conformance.
    pub osd_conformance: Option<LicenseConformance>,
    /// Downloaded or edited licence text, null until first fetched.
    pub full_text: Option<String>,
    /// Creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
    /// Last update time.
    pub updated_at: Option<chrono::DateTime<chrono::Utc>>,
}
