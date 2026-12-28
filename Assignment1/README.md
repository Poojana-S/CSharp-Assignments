# Assignment 1 – Utility Billing Calculator

## Slab Rules Used
- **0 – 100 units**: ₹2.50 / unit
- **101 – 200 units**: ₹4.00 / unit
- **201 – 400 units**: ₹6.00 / unit
- **Above 400 units**: ₹8.50 / unit (plus 10% surcharge on base bill)

## Fixed Charges (by Consumer Category)
- `Domestic`: ₹50
- `Commercial`: ₹150
- `Industrial`: ₹350

## Boundary Values Tested (Domestic, ₹0 initial rebate)
| Units | Base + Fixed | Surcharge | Rebate | Tax (5%) | Total |
|---:|---:|---:|---:|---:|---:|
| 100 | 300.00 | 0.00 | 20.00 | 14.00 | 294.00 |
| 101 | 304.00 | 0.00 | 0.00 | 15.20 | 319.20 |
| 200 | 700.00 | 0.00 | 0.00 | 35.00 | 735.00 |
| 201 | 706.00 | 0.00 | 0.00 | 35.30 | 741.30 |
| 400 | 1,900.00 | 0.00 | 0.00 | 95.00 | 1,995.00 |
| 401 | 1,908.50 | 190.85 | 0.00 | 104.97 | 2,204.32 |
