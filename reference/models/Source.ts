/** Reference to external evidence; never fetched by this crate. */
export interface Source {
  /** Opaque source locator. */
  locator: string
  /** Human-readable source description. */
  description: string | null
  /** Source format label, such as tei or epub; extensible, not a parser registry. */
  format: string | null
}
