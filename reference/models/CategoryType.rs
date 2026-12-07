/// Content category for categorized book types.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum CategoryType {
    /// `biblical`
    #[serde(rename = "biblical")]
    Biblical,
    /// `religious`
    #[serde(rename = "religious")]
    Religious,
    /// `literary`
    #[serde(rename = "literary")]
    Literary,
    /// `historical`
    #[serde(rename = "historical")]
    Historical,
    /// `paratext`
    #[serde(rename = "paratext")]
    Paratext,
}
