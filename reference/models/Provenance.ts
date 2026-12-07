/** Origin and transformation history of a value. */
export interface Provenance {
  /** Namespaced derivation method, for example source:transcription or ai:inference. */
  method: string
  /** Responsible person, software, or model and version. */
  agent: string | null
  /** Evidence consulted. */
  sources: Source[]
  /** Inputs from which this value was derived. */
  derivedFrom: Reference[]
}
