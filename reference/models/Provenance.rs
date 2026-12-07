/// Origin and transformation history of a value.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Provenance {
    /// Namespaced derivation method, for example source:transcription or ai:inference.
    pub method: String,
    /// Responsible person, software, or model and version.
    pub agent: Option<String>,
    /// Evidence consulted.
    pub sources: Vec<Source>,
    /// Inputs from which this value was derived.
    pub derived_from: Vec<Reference>,
}
