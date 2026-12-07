/** State of a conversion pipeline step. */
export interface ConversionStep {
  /** Step identifier. */
  id: ConversionStepId
  /** Display title. */
  title: string
  /** Current state. */
  state: ConversionStepState
  /** Step logs. */
  logs: ConversionLog[]
}
