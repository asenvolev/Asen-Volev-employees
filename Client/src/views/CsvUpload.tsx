import { useRef, useState, type FC } from "react"
import type { EmployeesPairSummary } from "../models";
import styled from 'styled-components';

const CsvUpload : FC = ()=>{
    const [file, setFile] = useState<File | null>(null);
    const fileInputRef = useRef<HTMLInputElement | null>(null);
    const [data, setData] = useState<EmployeesPairSummary| null>(null);
    const [error, setError] = useState<string | null>(null);
    const [isLoading, setIsLoading] = useState<boolean>(false);

    const onSubmit = async () => {
        if(!file){
            setError("Choose CSV file first.")
            return;
        }

        setIsLoading(true)
        try {
            const formData = new FormData();
            formData.append("file", file);

            const res = await fetch("/api/CSV", {
                method:"POST",
                body: formData
            });

            if(!res.ok){
                const text = await res.text();
                throw new Error(text || `Upload failed with status ${res.status}`);
            }

            const parsedData = (await res.json()) as EmployeesPairSummary;
            setData(parsedData);
            setError(null);
            
        } catch (error: unknown) {
            setError((error as Error)?.message ?? "Something went wrong!")
        } finally {
            setIsLoading(false);
        }
    }

    const onFileChange = () => {
        const file = fileInputRef.current?.files?.[0] ?? null;
        setFile(file);
        setError(null);
    }

    const onReset = () => {
        setFile(null);
        setData(null);
        setError(null);
        if(fileInputRef.current) {
            fileInputRef.current.value = "";
        }
    }

    return (
        <div>
            <h1>CSV Uploader</h1>
            <div>

                <label htmlFor="csv-input">Choose CSV file</label>
                <HiddenInput ref={fileInputRef} id={"csv-input"} type="file" accept=".csv,text/csv" onChange={onFileChange} />

                {file && (
                    <>
                        <button onClick={onSubmit} disabled={!file || isLoading}>
                            {isLoading ? "Loading" : "Upload"}
                        </button>
                        <button onClick={onReset} disabled={isLoading}>
                            {isLoading ? "Loading" : "Reset"}
                        </button>
                        <div>
                            <small> Selected: <em>{file.name}</em> {(file.size / 1024).toFixed()} KB </small>
                        </div>
                    </>
                )}

                
            </div>
            

            {error && (
                <ErrorMessage>
                    Error: {error}
                </ErrorMessage>
            )}



            {data && (
                <>

                    <h2>The pair who have worked together for the longest period of time: </h2>
                    <h3>Emp1: {data.employeeId1} Emp2: {data.employeeId2} Total Days Worked: {data.totalDays}</h3>

                    <div>
                        <Table>
                            <thead>
                                <tr>
                                    <th> Employee ID #1</th>
                                    <th> Employee ID #2</th>
                                    <th> Project ID</th>
                                    <th> Days worked</th>
                                </tr>
                            </thead>
                            <tbody>
                                {data.details.length ? (
                                    data.details.map((detail, index) =>(
                                        <tr key={index}>
                                            <td>{detail.employeeId1}</td>
                                            <td>{detail.employeeId2}</td>
                                            <td>{detail.projectId}</td>
                                            <td>{detail.daysWorked}</td>
                                        </tr>
                                    ))

                                ): (
                                    <tr>
                                        <td colSpan={4}> No details </td>
                                    </tr>
                                )}
                            </tbody>
                        </Table>
                    </div>
                </>
            )}

        </div>
    )
}

export default CsvUpload;

const HiddenInput = styled.input`
    display:none;
`;

const Table = styled.table`
    width:100%;
`;

const ErrorMessage = styled.div`
    color:red;
    
`;
